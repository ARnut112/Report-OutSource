Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text

Public Class SupabaseClient

    Private Shared ReadOnly SharedHttpClient As New HttpClient With {
        .Timeout = TimeSpan.FromSeconds(15)
    }

    Public Shared Function NormalizeBaseUrl(url As String) As String
        Dim clean As String = If(url, String.Empty).Trim().TrimEnd("/"c)
        If String.IsNullOrWhiteSpace(clean) Then
            Throw New ArgumentException("กรุณากรอก Supabase Project URL")
        End If

        Dim parsed As Uri = Nothing
        If Not Uri.TryCreate(clean, UriKind.Absolute, parsed) OrElse
           parsed.Scheme <> Uri.UriSchemeHttps Then
            Throw New ArgumentException("Supabase Project URL ต้องขึ้นต้นด้วย https:// เช่น https://xxxx.supabase.co")
        End If

        Return clean
    End Function

    Public Shared Function GetActiveConfig() As (BaseUrl As String, ApiKey As String)
        Dim settings As DatabaseSettings = DatabaseSettingsService.LoadSettings()
        Dim baseUrl As String = NormalizeBaseUrl(settings.SupabaseUrl)
        Dim apiKey As String = DatabaseSettingsService.UnprotectPassword(settings.ProtectedSupabaseApiKeyBase64)

        If String.IsNullOrWhiteSpace(apiKey) Then
            Throw New ApplicationException("ยังไม่ได้ตั้งค่า Supabase API Key กรุณาไปที่เมนู 'ตั้งค่า' → 'ตั้งค่าการเชื่อมต่อฐานข้อมูล...'")
        End If

        Return (baseUrl, apiKey.Trim())
    End Function

    Public Shared Function CreateRequest(
        method As HttpMethod,
        baseUrl As String,
        apiKey As String,
        relativePathAndQuery As String,
        Optional jsonBody As String = Nothing,
        Optional preferHeader As String = Nothing) As HttpRequestMessage

        Dim fullUrl As String = $"{baseUrl.TrimEnd("/"c)}/rest/v1/{relativePathAndQuery.TrimStart("/"c)}"
        Dim request As New HttpRequestMessage(method, fullUrl)
        request.Headers.Add("apikey", apiKey)

        ' คีย์แบบใหม่ sb_publishable_... ไม่ใช่ JWT หากส่งใน Authorization: Bearer จะได้ HTTP 401
        If Not apiKey.StartsWith("sb_", StringComparison.OrdinalIgnoreCase) Then
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", apiKey)
        End If

        request.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))

        If Not String.IsNullOrEmpty(preferHeader) Then
            request.Headers.Add("Prefer", preferHeader)
        End If

        If jsonBody IsNot Nothing Then
            request.Content = New StringContent(jsonBody, Encoding.UTF8, "application/json")
        End If

        Return request
    End Function

    Public Shared Function SendSync(request As HttpRequestMessage) As (StatusCode As HttpStatusCode, IsSuccess As Boolean, Body As String)
        Using req = request
            Using response As HttpResponseMessage = Task.Run(
                Function() SharedHttpClient.SendAsync(req)).GetAwaiter().GetResult()

                Dim body As String = Task.Run(
                    Function() response.Content.ReadAsStringAsync()).GetAwaiter().GetResult()
                Return (response.StatusCode, response.IsSuccessStatusCode, body)
            End Using
        End Using
    End Function

    Public Shared Async Function TestConnectionAsync(supabaseUrl As String, plainApiKey As String) As Task(Of (Success As Boolean, Message As String))
        Dim baseUrl As String
        Try
            baseUrl = NormalizeBaseUrl(supabaseUrl)
        Catch ex As Exception
            Return (False, ex.Message)
        End Try

        Dim cleanKey As String = If(plainApiKey, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(cleanKey) Then
            Return (False, "กรุณากรอก Supabase API Key (anon / publishable key)")
        End If

        Try
            Using request = CreateRequest(HttpMethod.Get, baseUrl, cleanKey, "repair_reports?select=repair_report_id&limit=1")
                Using response As HttpResponseMessage = Await SharedHttpClient.SendAsync(request).ConfigureAwait(False)
                    If response.IsSuccessStatusCode Then
                        Return (True, "เชื่อมต่อ Supabase สำเร็จ (พบตาราง repair_reports)")
                    End If

                    Dim bodyText As String = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    Dim shortDetail As String = If(String.IsNullOrWhiteSpace(bodyText), String.Empty,
                        " — " & If(bodyText.Length > 180, bodyText.Substring(0, 180) & "...", bodyText))

                    Select Case response.StatusCode
                        Case HttpStatusCode.Unauthorized
                            Return (False, $"เชื่อมต่อไม่ได้ (401): {shortDetail.TrimStart(" "c, "—"c)}")
                        Case HttpStatusCode.Forbidden
                            Return (False, $"เชื่อมต่อไม่ได้ (403): สิทธิ์/Policy (RLS) ไม่อนุญาต{shortDetail}")
                        Case HttpStatusCode.NotFound
                            Return (False, "เชื่อมต่อ Supabase ได้ แต่ยังไม่พบตาราง repair_reports กรุณารันสคริปต์ SQL ใน Supabase SQL Editor ก่อน")
                        Case Else
                            Return (False, $"เชื่อมต่อ Supabase ไม่สำเร็จ (HTTP {CInt(response.StatusCode)}){shortDetail}")
                    End Select
                End Using
            End Using

        Catch ex As TaskCanceledException
            Return (False, "หมดเวลาเชื่อมต่อกับ Supabase กรุณาตรวจสอบอินเทอร์เน็ต")
        Catch ex As HttpRequestException
            Return (False, "ไม่สามารถเชื่อมต่อ Supabase URL ได้ กรุณาตรวจสอบอินเทอร์เน็ตและ URL")
        Catch ex As Exception
            Return (False, "เชื่อมต่อ Supabase ไม่สำเร็จ กรุณาตรวจสอบการตั้งค่า")
        End Try
    End Function

    Public Shared Function EscapeQueryValue(value As String) As String
        Return Uri.EscapeDataString(If(value, String.Empty).Trim())
    End Function

End Class

