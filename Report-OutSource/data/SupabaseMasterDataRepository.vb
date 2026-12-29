Imports System.Net
Imports System.Net.Http
Imports System.Text.Json

Public Class SupabaseMasterDataRepository
    Implements IMasterDataRepository

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {
        .PropertyNameCaseInsensitive = True
    }

    Private Class DepartmentDto
        Public Property department_id As Integer
        Public Property department_name As String
    End Class

    Private Class MachineDto
        Public Property machine_id As Integer
        Public Property department_id As Integer
        Public Property machine_name As String
    End Class

    Private Class StatusDto
        Public Property status_name As String
        Public Property sort_order As Integer
    End Class

    Public Function GetDepartments() As List(Of String) Implements IMasterDataRepository.GetDepartments
        Dim config = SupabaseClient.GetActiveConfig()
        Dim resp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, "departments?select=department_id,department_name&order=department_name.asc"))

        If Not resp.IsSuccess Then
            Throw New ApplicationException($"โหลดแผนกจาก Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
        End If

        Dim dtos = JsonSerializer.Deserialize(Of List(Of DepartmentDto))(resp.Body, JsonOptions)
        Dim result As New List(Of String)()
        If dtos IsNot Nothing Then
            For Each dto In dtos
                If Not String.IsNullOrWhiteSpace(dto.department_name) Then
                    result.Add(dto.department_name)
                End If
            Next
        End If
        Return result
    End Function

    Private Function FindDepartmentId(departmentName As String) As Integer?
        Dim cleanDept As String = If(departmentName, String.Empty).Trim()
        If String.IsNullOrEmpty(cleanDept) Then Return Nothing

        Dim config = SupabaseClient.GetActiveConfig()
        Dim query As String = $"departments?select=department_id,department_name&department_name=eq.{SupabaseClient.EscapeQueryValue(cleanDept)}&limit=1"
        Dim resp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, query))

        If Not resp.IsSuccess Then
            Throw New ApplicationException($"ค้นหาแผนกบน Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
        End If

        Dim dtos = JsonSerializer.Deserialize(Of List(Of DepartmentDto))(resp.Body, JsonOptions)
        If dtos IsNot Nothing AndAlso dtos.Count > 0 Then
            Return dtos(0).department_id
        End If
        Return Nothing
    End Function

    Public Function GetMachinesByDepartment(departmentName As String) As List(Of String) Implements IMasterDataRepository.GetMachinesByDepartment
        Dim result As New List(Of String)()
        Dim deptId As Integer? = FindDepartmentId(departmentName)
        If Not deptId.HasValue Then Return result

        Dim config = SupabaseClient.GetActiveConfig()
        Dim query As String = $"machines?select=machine_id,department_id,machine_name&department_id=eq.{deptId.Value}&order=machine_name.asc"
        Dim resp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, query))

        If Not resp.IsSuccess Then
            Throw New ApplicationException($"โหลดรายการเครื่องจาก Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
        End If

        Dim dtos = JsonSerializer.Deserialize(Of List(Of MachineDto))(resp.Body, JsonOptions)
        If dtos IsNot Nothing Then
            For Each dto In dtos
                If Not String.IsNullOrWhiteSpace(dto.machine_name) Then
                    result.Add(dto.machine_name)
                End If
            Next
        End If
        Return result
    End Function

    Public Function GetAllMachinesByDepartment() As Dictionary(Of String, List(Of String)) Implements IMasterDataRepository.GetAllMachinesByDepartment
        Dim result As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)
        Dim config = SupabaseClient.GetActiveConfig()

        Dim deptResp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, "departments?select=department_id,department_name&order=department_name.asc"))
        If Not deptResp.IsSuccess Then
            Throw New ApplicationException($"โหลดแผนกจาก Supabase ไม่สำเร็จ (HTTP {CInt(deptResp.StatusCode)})")
        End If

        Dim deptDtos = JsonSerializer.Deserialize(Of List(Of DepartmentDto))(deptResp.Body, JsonOptions)
        Dim idToName As New Dictionary(Of Integer, String)()
        If deptDtos IsNot Nothing Then
            For Each d In deptDtos
                If Not String.IsNullOrWhiteSpace(d.department_name) Then
                    idToName(d.department_id) = d.department_name
                    result(d.department_name) = New List(Of String)()
                End If
            Next
        End If

        If idToName.Count = 0 Then Return result

        Dim machineResp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, "machines?select=machine_id,department_id,machine_name&order=machine_name.asc"))
        If machineResp.IsSuccess Then
            Dim machineDtos = JsonSerializer.Deserialize(Of List(Of MachineDto))(machineResp.Body, JsonOptions)
            If machineDtos IsNot Nothing Then
                For Each m In machineDtos
                    Dim deptName As String = Nothing
                    If idToName.TryGetValue(m.department_id, deptName) AndAlso Not String.IsNullOrWhiteSpace(m.machine_name) Then
                        result(deptName).Add(m.machine_name)
                    End If
                Next
            End If
        End If

        Return result
    End Function

    Public Function GetStatuses() As List(Of String) Implements IMasterDataRepository.GetStatuses
        Dim statuses As New List(Of String)()
        Try
            Dim config = SupabaseClient.GetActiveConfig()
            Dim resp = SupabaseClient.SendSync(
                SupabaseClient.CreateRequest(HttpMethod.Get, config.BaseUrl, config.ApiKey, "repair_statuses?select=status_name,sort_order&order=sort_order.asc,status_name.asc"))

            If resp.IsSuccess Then
                Dim dtos = JsonSerializer.Deserialize(Of List(Of StatusDto))(resp.Body, JsonOptions)
                If dtos IsNot Nothing Then
                    For Each s In dtos
                        If Not String.IsNullOrWhiteSpace(s.status_name) Then
                            statuses.Add(s.status_name)
                        End If
                    Next
                End If
            End If
        Catch
            Return New List(Of String)(MasterDataRepository.DefaultStatuses)
        End Try

        If statuses.Count = 0 Then
            Return New List(Of String)(MasterDataRepository.DefaultStatuses)
        End If
        Return statuses
    End Function

    Public Sub AddDepartment(departmentName As String) Implements IMasterDataRepository.AddDepartment
        Dim cleanName As String = If(departmentName, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(cleanName) Then
            Throw New ArgumentException("กรุณากรอกชื่อแผนกก่อนกดเพิ่ม")
        End If
        If cleanName.Length > 100 Then
            Throw New ArgumentException("ชื่อแผนกต้องมีความยาวไม่เกิน 100 ตัวอักษร")
        End If

        Dim config = SupabaseClient.GetActiveConfig()
        Dim json As String = JsonSerializer.Serialize(New With {.department_name = cleanName})
        Dim resp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Post, config.BaseUrl, config.ApiKey, "departments", json, "return=minimal"))

        If resp.StatusCode = HttpStatusCode.Conflict Then
            Throw New ApplicationException($"มีแผนก '{cleanName}' อยู่ในฐานข้อมูลแล้ว")
        End If
        If Not resp.IsSuccess Then
            Throw New ApplicationException($"เพิ่มแผนกบน Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
        End If
    End Sub

    Public Sub DeleteDepartment(departmentName As String) Implements IMasterDataRepository.DeleteDepartment
        Dim cleanName As String = If(departmentName, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(cleanName) Then
            Throw New ArgumentException("กรุณาเลือกแผนกที่ต้องการลบก่อน")
        End If

        Dim config = SupabaseClient.GetActiveConfig()
        Dim query As String = $"departments?department_name=eq.{SupabaseClient.EscapeQueryValue(cleanName)}"
        Dim resp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Delete, config.BaseUrl, config.ApiKey, query, preferHeader:="return=minimal"))

        If Not resp.IsSuccess Then
            Throw New ApplicationException($"ลบแผนกบน Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
        End If
    End Sub

    Public Sub AddMachine(departmentName As String, machineName As String) Implements IMasterDataRepository.AddMachine
        Dim cleanDept As String = If(departmentName, String.Empty).Trim()
        Dim cleanMachine As String = If(machineName, String.Empty).Trim()

        If String.IsNullOrWhiteSpace(cleanDept) Then
            Throw New ArgumentException("กรุณาเลือกแผนกก่อนเพิ่มเครื่อง")
        End If
        If String.IsNullOrWhiteSpace(cleanMachine) Then
            Throw New ArgumentException("กรุณากรอกชื่อเครื่องก่อนกดเพิ่ม")
        End If
        If cleanMachine.Length > 100 Then
            Throw New ArgumentException("ชื่อเครื่องต้องมีความยาวไม่เกิน 100 ตัวอักษร")
        End If

        Dim deptId As Integer? = FindDepartmentId(cleanDept)
        If Not deptId.HasValue Then
            Throw New ApplicationException($"ไม่พบแผนก '{cleanDept}' บน Supabase")
        End If

        Dim config = SupabaseClient.GetActiveConfig()
        Dim json As String = JsonSerializer.Serialize(New With {
            .department_id = deptId.Value,
            .machine_name = cleanMachine
        })
        Dim resp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Post, config.BaseUrl, config.ApiKey, "machines", json, "return=minimal"))

        If resp.StatusCode = HttpStatusCode.Conflict Then
            Throw New ApplicationException($"มีเครื่อง '{cleanMachine}' ในแผนก '{cleanDept}' แล้ว")
        End If
        If Not resp.IsSuccess Then
            Throw New ApplicationException($"เพิ่มเครื่องบน Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
        End If
    End Sub

    Public Sub DeleteMachine(departmentName As String, machineName As String) Implements IMasterDataRepository.DeleteMachine
        Dim cleanDept As String = If(departmentName, String.Empty).Trim()
        Dim cleanMachine As String = If(machineName, String.Empty).Trim()

        If String.IsNullOrWhiteSpace(cleanDept) OrElse String.IsNullOrWhiteSpace(cleanMachine) Then
            Throw New ArgumentException("กรุณาเลือกแผนกและเครื่องที่ต้องการลบก่อน")
        End If

        Dim deptId As Integer? = FindDepartmentId(cleanDept)
        If Not deptId.HasValue Then
            Throw New ApplicationException($"ไม่พบแผนก '{cleanDept}' บน Supabase")
        End If

        Dim config = SupabaseClient.GetActiveConfig()
        Dim query As String = $"machines?department_id=eq.{deptId.Value}&machine_name=eq.{SupabaseClient.EscapeQueryValue(cleanMachine)}"
        Dim resp = SupabaseClient.SendSync(
            SupabaseClient.CreateRequest(HttpMethod.Delete, config.BaseUrl, config.ApiKey, query, preferHeader:="return=minimal"))

        If Not resp.IsSuccess Then
            Throw New ApplicationException($"ลบเครื่องบน Supabase ไม่สำเร็จ (HTTP {CInt(resp.StatusCode)})")
        End If
    End Sub

End Class

