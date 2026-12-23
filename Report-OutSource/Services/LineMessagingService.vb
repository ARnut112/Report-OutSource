Imports System.Globalization
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Text.Json

Public Class LineMessagingService

    Private Const PushEndpoint As String = "https://api.line.me/v2/bot/message/push"
    Private Const MaxLineTextLength As Integer = 4900

    Private Shared ReadOnly SharedHttpClient As New HttpClient With {
        .Timeout = TimeSpan.FromSeconds(15)
    }

    Public Shared Function BuildDailySummaryMessage(
        reportDate As Date,
        reports As IReadOnlyCollection(Of RepairReport)) As String

        Dim thaiCulture As CultureInfo = CultureInfo.GetCultureInfo("th-TH")
        Dim dateLabel As String = reportDate.ToString("d MMMM yyyy", thaiCulture)

        Dim sb As New StringBuilder()
        sb.AppendLine($"📋 สรุปรายงานแจ้งซ่อมประจำวันที่ {dateLabel}")

        If reports Is Nothing OrElse reports.Count = 0 Then
            sb.AppendLine("ไม่มีรายการแจ้งซ่อมในวันนี้")
            Return sb.ToString().TrimEnd()
        End If

        Dim totalMinutes As Integer = 0
        Dim statusCounts As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        For Each report In reports
            If report Is Nothing Then Continue For
            totalMinutes += report.DurationMinutes
            Dim status As String = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status.Trim())
            If statusCounts.ContainsKey(status) Then
                statusCounts(status) += 1
            Else
                statusCounts(status) = 1
            End If
        Next

        sb.AppendLine($"รวมทั้งหมด: {reports.Count} รายการ | เวลาซ่อมรวม: {totalMinutes} นาที")

        Dim orderedStatuses As String() = {"รับแจ้ง", "ตรวจสอบ", "รอซ่อม", "กำลังซ่อม", "เสร็จสิ้น"}
        Dim summaryParts As New List(Of String)()
        For Each statusName In orderedStatuses
            If statusCounts.ContainsKey(statusName) Then
                summaryParts.Add($"{statusName} {statusCounts(statusName)}")
                statusCounts.Remove(statusName)
            End If
        Next
        For Each kvp In statusCounts
            summaryParts.Add($"{kvp.Key} {kvp.Value}")
        Next
        If summaryParts.Count > 0 Then
            sb.AppendLine("สถานะ: " & String.Join(" • ", summaryParts))
        End If

        sb.AppendLine("----------------------")

        Dim itemNumber As Integer = 1
        For Each report In reports
            If report Is Nothing Then Continue For

            Dim timeText As String = report.ReportTime.ToString("hh\:mm")
            Dim dept As String = If(report.Department, String.Empty).Trim()
            Dim machine As String = If(report.Machine, String.Empty).Trim()
            Dim symptom As String = If(report.Symptom, String.Empty).Trim()
            Dim resolution As String = If(report.Resolution, String.Empty).Trim()
            If String.IsNullOrEmpty(resolution) Then
                resolution = "-"
            End If
            Dim status As String = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status.Trim())

            Dim lineBlock As String =
                $"{itemNumber}. [{timeText}] {dept} - {machine} ({status}, {report.DurationMinutes} นาที)" &
                Environment.NewLine &
                $"   อาการ: {symptom}" &
                Environment.NewLine &
                $"   วิธีแก้ไข: {resolution}" &
                Environment.NewLine

            If sb.Length + lineBlock.Length > MaxLineTextLength Then
                Dim remaining As Integer = reports.Count - itemNumber + 1
                sb.AppendLine($"... และอีก {remaining} รายการ (ดูรายละเอียดครบในไฟล์ Excel)")
                Exit For
            End If

            sb.Append(lineBlock)
            itemNumber += 1
        Next

        Return sb.ToString().TrimEnd()
    End Function

    Public Shared Async Function SendTextMessageAsync(
        targetId As String,
        plainChannelAccessToken As String,
        messageText As String) As Task(Of (Success As Boolean, Message As String))

        Try
            LineSettingsService.ValidateTargetId(targetId)
        Catch ex As Exception
            Return (False, ex.Message)
        End Try

        Dim cleanToken As String = If(plainChannelAccessToken, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(cleanToken) Then
            Return (False, "กรุณากรอก Channel Access Token")
        End If

        Dim cleanMessage As String = If(messageText, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(cleanMessage) Then
            Return (False, "ข้อความที่จะส่งว่างเปล่า")
        End If

        If cleanMessage.Length > 5000 Then
            cleanMessage = cleanMessage.Substring(0, 4990) & "..."
        End If

        Dim payload = New With {
            .to = targetId.Trim(),
            .messages = New Object() {
                New With {
                    .type = "text",
                    .text = cleanMessage
                }
            }
        }

        Try
            Using request As New HttpRequestMessage(HttpMethod.Post, PushEndpoint)
                request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", cleanToken)
                Dim jsonBody As String = JsonSerializer.Serialize(payload)
                request.Content = New StringContent(jsonBody, Encoding.UTF8, "application/json")

                Using response As HttpResponseMessage = Await SharedHttpClient.SendAsync(request)
                    If response.IsSuccessStatusCode Then
                        Return (True, "ส่งข้อความเข้า LINE สำเร็จ")
                    End If

                    Select Case response.StatusCode
                        Case HttpStatusCode.Unauthorized
                            Return (False, "ส่งไม่สำเร็จ (401): Channel Access Token ไม่ถูกต้องหรือหมดอายุ")
                        Case HttpStatusCode.BadRequest
                            Return (False, "ส่งไม่สำเร็จ (400): กรุณาตรวจสอบ User ID / Group ID หรือสิทธิ์บอทในกลุ่ม")
                        Case HttpStatusCode.Forbidden
                            Return (False, "ส่งไม่สำเร็จ (403): บอทไม่มีสิทธิ์ส่งข้อความไปยังปลายทางนี้")
                        Case CType(429, HttpStatusCode)
                            Return (False, "ส่งไม่สำเร็จ (429): เกินโควตาข้อความของ LINE OA ในเดือนนี้")
                        Case Else
                            Return (False, $"ส่งข้อความเข้า LINE ไม่สำเร็จ (HTTP {CInt(response.StatusCode)})")
                    End Select
                End Using
            End Using

        Catch ex As TaskCanceledException
            Return (False, "หมดเวลาเชื่อมต่อกับ LINE API กรุณาตรวจสอบอินเทอร์เน็ตแล้วลองใหม่")
        Catch ex As HttpRequestException
            Return (False, "ไม่สามารถเชื่อมต่อ LINE API ได้ กรุณาตรวจสอบอินเทอร์เน็ต")
        Catch ex As Exception
            Return (False, "ส่งข้อความเข้า LINE ไม่สำเร็จ กรุณาลองใหม่อีกครั้ง")
        End Try
    End Function

    Public Shared Async Function SendTestMessageAsync(
        targetId As String,
        plainChannelAccessToken As String) As Task(Of (Success As Boolean, Message As String))

        Dim testText As String =
            "✅ ทดสอบการเชื่อมต่อ LINE OA จากโปรแกรม Report-OutSource สำเร็จ" &
            Environment.NewLine &
            $"เวลา: {DateTime.Now.ToString("d MMMM yyyy HH:mm:ss", CultureInfo.GetCultureInfo("th-TH"))}"

        Return Await SendTextMessageAsync(targetId, plainChannelAccessToken, testText)
    End Function

    Public Shared Async Function SendDailyReportAsync(
        reportDate As Date,
        reports As IReadOnlyCollection(Of RepairReport)) As Task(Of (Success As Boolean, Message As String))

        Dim settings As LineSettings
        Dim plainToken As String
        Try
            settings = LineSettingsService.LoadSettings()
            If String.IsNullOrWhiteSpace(settings.TargetId) OrElse
               String.IsNullOrWhiteSpace(settings.ProtectedChannelAccessTokenBase64) Then
                Return (False, "ยังไม่ได้ตั้งค่า LINE OA กรุณาไปที่เมนู 'ตั้งค่า' → 'ตั้งค่า LINE OA...' ก่อน")
            End If
            plainToken = LineSettingsService.UnprotectToken(settings.ProtectedChannelAccessTokenBase64)
        Catch ex As Exception
            Return (False, ex.Message)
        End Try

        Dim summaryText As String = BuildDailySummaryMessage(reportDate, reports)
        Return Await SendTextMessageAsync(settings.TargetId, plainToken, summaryText)
    End Function

End Class
