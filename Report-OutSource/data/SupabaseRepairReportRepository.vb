Imports System.Globalization
Imports System.Net.Http
Imports System.Text.Json

Public Class SupabaseRepairReportRepository
    Implements IRepairReportRepository

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {
        .PropertyNameCaseInsensitive = True
    }

    Private Class SupabaseReportDto
        Public Property repair_report_id As Integer
        Public Property report_date As String
        Public Property report_time As String
        Public Property department As String
        Public Property machine As String
        Public Property symptom As String
        Public Property duration_minutes As Integer
        Public Property resolution As String
        Public Property status As String
    End Class

    Private Shared Function MapToModel(dto As SupabaseReportDto) As RepairReport
        Dim parsedDate As Date = Date.Today
        If Not String.IsNullOrWhiteSpace(dto.report_date) Then
            Date.TryParseExact(dto.report_date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate)
        End If

        Dim parsedTime As TimeSpan = TimeSpan.Zero
        If Not String.IsNullOrWhiteSpace(dto.report_time) Then
            TimeSpan.TryParse(dto.report_time, CultureInfo.InvariantCulture, parsedTime)
        End If

        Return New RepairReport With {
            .RepairReportId = dto.repair_report_id,
            .ReportDate = parsedDate,
            .ReportTime = parsedTime,
            .Department = If(dto.department, String.Empty),
            .Machine = If(dto.machine, String.Empty),
            .Symptom = If(dto.symptom, String.Empty),
            .DurationMinutes = dto.duration_minutes,
            .Resolution = If(dto.resolution, String.Empty),
            .Status = If(String.IsNullOrWhiteSpace(dto.status), "รับแจ้ง", dto.status)
        }
    End Function

    Public Function GetByDate(reportDate As Date) As List(Of RepairReport) Implements IRepairReportRepository.GetByDate
        Try
            Dim config = SupabaseClient.GetActiveConfig()
            Dim dateStr As String = reportDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            Dim query As String =
                $"repair_reports?select=repair_report_id,report_date,report_time,department,machine,symptom,duration_minutes,resolution,status&report_date=eq.{dateStr}&order=report_time.asc,repair_report_id.asc"

            Dim resp = SupabaseClient.SendSync(
                SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, query))

            If Not resp.IsSuccess Then
                Throw New ApplicationException($"โหลดรายการแจ้งซ่อมจาก Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
            End If

            Dim dtos = JsonSerializer.Deserialize(Of List(Of SupabaseReportDto))(resp.Body, JsonOptions)
            Dim result As New List(Of RepairReport)()
            If dtos IsNot Nothing Then
                For Each dto In dtos
                    result.Add(MapToModel(dto))
                Next
            End If
            Return result

        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("ไม่สามารถโหลดรายการแจ้งซ่อมจาก Supabase ได้ กรุณาตรวจสอบอินเทอร์เน็ตและการตั้งค่า", ex)
        End Try
    End Function

    Public Function GetByDateRange(
        startDate As Date?,
        endDate As Date?,
        Optional department As String = Nothing,
        Optional status As String = Nothing) As List(Of RepairReport) Implements IRepairReportRepository.GetByDateRange

        Try
            Dim config = SupabaseClient.GetActiveConfig()
            Dim filters As New List(Of String) From {
                "select=repair_report_id,report_date,report_time,department,machine,symptom,duration_minutes,resolution,status"
            }

            If startDate.HasValue Then
                filters.Add($"report_date=gte.{startDate.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}")
            End If
            If endDate.HasValue Then
                filters.Add($"report_date=lte.{endDate.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}")
            End If
            If Not String.IsNullOrWhiteSpace(department) Then
                filters.Add($"department=eq.{SupabaseClient.EscapeQueryValue(department)}")
            End If
            If Not String.IsNullOrWhiteSpace(status) Then
                filters.Add($"status=eq.{SupabaseClient.EscapeQueryValue(status)}")
            End If
            filters.Add("order=report_date.desc,report_time.desc,repair_report_id.desc")

            Dim query As String = "repair_reports?" & String.Join("&", filters)
            Dim resp = SupabaseClient.SendSync(
                SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, query))

            If Not resp.IsSuccess Then
                Throw New ApplicationException($"โหลดรายงานจาก Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
            End If

            Dim dtos = JsonSerializer.Deserialize(Of List(Of SupabaseReportDto))(resp.Body, JsonOptions)
            Dim result As New List(Of RepairReport)()
            If dtos IsNot Nothing Then
                For Each dto In dtos
                    result.Add(MapToModel(dto))
                Next
            End If
            Return result

        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("ไม่สามารถโหลดรายงานตามช่วงวันที่จาก Supabase ได้ กรุณาตรวจสอบอินเทอร์เน็ตและการตั้งค่า", ex)
        End Try
    End Function

    Public Sub Add(report As RepairReport) Implements IRepairReportRepository.Add
        If report Is Nothing Then
            Throw New ArgumentNullException(NameOf(report), "ไม่พบข้อมูลรายการแจ้งซ่อม")
        End If

        Try
            Dim config = SupabaseClient.GetActiveConfig()
            Dim payload = New With {
                .report_date = report.ReportDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                .report_time = report.ReportTime.ToString("hh\:mm\:ss", CultureInfo.InvariantCulture),
                .department = If(report.Department, String.Empty).Trim(),
                .machine = If(report.Machine, String.Empty).Trim(),
                .symptom = If(report.Symptom, String.Empty).Trim(),
                .duration_minutes = report.DurationMinutes,
                .resolution = If(report.Resolution, String.Empty).Trim(),
                .status = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status.Trim())
            }

            Dim json As String = JsonSerializer.Serialize(payload)
            Dim resp = SupabaseClient.SendSync(
                SupabaseClient.CreateRequest(HttpMethod.Post, config.BaseUrl, config.ApiKey, "repair_reports", json, "return=minimal"))

            If Not resp.IsSuccess Then
                Throw New ApplicationException($"บันทึกรายการแจ้งซ่อมลง Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)}): {resp.Body}")
            End If

        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("บันทึกรายการแจ้งซ่อมลง Supabase ไม่สำเร็จ กรุณาตรวจสอบอินเทอร์เน็ตและการตั้งค่า", ex)
        End Try
    End Sub

    Public Sub Update(report As RepairReport) Implements IRepairReportRepository.Update
        If report Is Nothing Then
            Throw New ArgumentNullException(NameOf(report), "ไม่พบข้อมูลรายการแจ้งซ่อม")
        End If
        If report.RepairReportId <= 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(report), "รหัสรายการแจ้งซ่อมไม่ถูกต้อง")
        End If

        Try
            Dim config = SupabaseClient.GetActiveConfig()
            Dim payload = New With {
                .report_date = report.ReportDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                .report_time = report.ReportTime.ToString("hh\:mm\:ss", CultureInfo.InvariantCulture),
                .department = If(report.Department, String.Empty).Trim(),
                .machine = If(report.Machine, String.Empty).Trim(),
                .symptom = If(report.Symptom, String.Empty).Trim(),
                .duration_minutes = report.DurationMinutes,
                .resolution = If(report.Resolution, String.Empty).Trim(),
                .status = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status.Trim())
            }

            Dim json As String = JsonSerializer.Serialize(payload)
            Dim query As String = $"repair_reports?repair_report_id=eq.{report.RepairReportId}"
            Dim resp = SupabaseClient.SendSync(
                SupabaseClient.CreateRequest(HttpMethod.Patch, config.BaseUrl, config.ApiKey, query, json, "return=representation"))

            If Not resp.IsSuccess Then
                Throw New ApplicationException($"แก้ไขรายการแจ้งซ่อมบน Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
            End If

            Dim updated = JsonSerializer.Deserialize(Of List(Of SupabaseReportDto))(resp.Body, JsonOptions)
            If updated Is Nothing OrElse updated.Count = 0 Then
                Throw New ApplicationException("ไม่พบรายการแจ้งซ่อมที่ต้องการแก้ไข")
            End If

        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("แก้ไขรายการแจ้งซ่อมบน Supabase ไม่สำเร็จ", ex)
        End Try
    End Sub

    Public Sub Delete(repairReportId As Integer) Implements IRepairReportRepository.Delete
        If repairReportId <= 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(repairReportId), "รหัสรายการแจ้งซ่อมไม่ถูกต้อง")
        End If

        Try
            Dim config = SupabaseClient.GetActiveConfig()
            Dim query As String = $"repair_reports?repair_report_id=eq.{repairReportId}"
            Dim resp = SupabaseClient.SendSync(
                SupabaseClient.CreateRequest(HttpMethod.Delete, config.BaseUrl, config.ApiKey, query, preferHeader:="return=representation"))

            If Not resp.IsSuccess Then
                Throw New ApplicationException($"ลบรายการแจ้งซ่อมบน Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
            End If

            Dim deleted = JsonSerializer.Deserialize(Of List(Of SupabaseReportDto))(resp.Body, JsonOptions)
            If deleted Is Nothing OrElse deleted.Count = 0 Then
                Throw New ApplicationException("ไม่พบรายการแจ้งซ่อมที่ต้องการลบ")
            End If

        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("ลบรายการแจ้งซ่อมบน Supabase ไม่สำเร็จ กรุณาตรวจสอบอินเทอร์เน็ตและการตั้งค่า", ex)
        End Try
    End Sub

End Class

