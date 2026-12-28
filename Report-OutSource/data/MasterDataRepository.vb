Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class MasterDataRepository
    Implements IMasterDataRepository

    Public Shared ReadOnly DefaultStatuses As String() = {
        "รับแจ้ง",
        "ตรวจสอบ",
        "รอซ่อม",
        "กำลังซ่อม",
        "เสร็จสิ้น"
    }

    Public Function GetDepartments() As List(Of String) Implements IMasterDataRepository.GetDepartments
        Dim departments As New List(Of String)()

        Using connection As SqlConnection = DbConnection.CreateConnection()
            Using command As New SqlCommand(
                "SELECT DepartmentName FROM dbo.Departments ORDER BY DepartmentName;",
                connection)

                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        If Not reader.IsDBNull(0) Then
                            departments.Add(reader.GetString(0))
                        End If
                    End While
                End Using
            End Using
        End Using

        Return departments
    End Function

    Public Function GetMachinesByDepartment(departmentName As String) As List(Of String) Implements IMasterDataRepository.GetMachinesByDepartment
        Dim cleanDept As String = If(departmentName, String.Empty).Trim()
        Dim machines As New List(Of String)()
        If String.IsNullOrEmpty(cleanDept) Then
            Return machines
        End If

        Using connection As SqlConnection = DbConnection.CreateConnection()
            Using command As New SqlCommand(
                "SELECT m.MachineName " &
                "FROM dbo.Machines AS m " &
                "INNER JOIN dbo.Departments AS d ON d.DepartmentId = m.DepartmentId " &
                "WHERE d.DepartmentName = @DepartmentName " &
                "ORDER BY m.MachineName;",
                connection)

                command.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 100).Value = cleanDept
                connection.Open()

                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        If Not reader.IsDBNull(0) Then
                            machines.Add(reader.GetString(0))
                        End If
                    End While
                End Using
            End Using
        End Using

        Return machines
    End Function

    Public Function GetAllMachinesByDepartment() As Dictionary(Of String, List(Of String)) Implements IMasterDataRepository.GetAllMachinesByDepartment
        Dim result As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)

        Using connection As SqlConnection = DbConnection.CreateConnection()
            Using command As New SqlCommand(
                "SELECT d.DepartmentName, m.MachineName " &
                "FROM dbo.Departments AS d " &
                "LEFT JOIN dbo.Machines AS m ON m.DepartmentId = d.DepartmentId " &
                "ORDER BY d.DepartmentName, m.MachineName;",
                connection)

                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        If reader.IsDBNull(0) Then Continue While
                        Dim deptName As String = reader.GetString(0)

                        If Not result.ContainsKey(deptName) Then
                            result(deptName) = New List(Of String)()
                        End If

                        If Not reader.IsDBNull(1) Then
                            result(deptName).Add(reader.GetString(1))
                        End If
                    End While
                End Using
            End Using
        End Using

        Return result
    End Function

    Public Function GetStatuses() As List(Of String) Implements IMasterDataRepository.GetStatuses
        Dim statuses As New List(Of String)()

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "SELECT StatusName FROM dbo.RepairStatuses ORDER BY SortOrder, StatusName;",
                    connection)

                    connection.Open()
                    Using reader As SqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            If Not reader.IsDBNull(0) Then
                                statuses.Add(reader.GetString(0))
                            End If
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Return New List(Of String)(DefaultStatuses)
        End Try

        If statuses.Count = 0 Then
            Return New List(Of String)(DefaultStatuses)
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

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "INSERT INTO dbo.Departments (DepartmentName) VALUES (@DepartmentName);",
                    connection)

                    command.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 100).Value = cleanName
                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            Throw New ApplicationException($"มีแผนก '{cleanName}' อยู่ในฐานข้อมูลแล้ว", ex)
        Catch ex As SqlException When ex.Number = 208
            Throw New ApplicationException(
                "ยังไม่พบตาราง dbo.Departments กรุณาไปที่แท็บ 'การเชื่อมต่อฐานข้อมูล' → กด 'สร้างสคริปต์' เพื่อนำไปรันใน SSMS ก่อน", ex)
        Catch ex As Exception
            Throw New ApplicationException("เพิ่มแผนกไม่สำเร็จ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try
    End Sub

    Public Sub DeleteDepartment(departmentName As String) Implements IMasterDataRepository.DeleteDepartment
        Dim cleanName As String = If(departmentName, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(cleanName) Then
            Throw New ArgumentException("กรุณาเลือกแผนกที่ต้องการลบก่อน")
        End If

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "DELETE FROM dbo.Departments WHERE DepartmentName = @DepartmentName;",
                    connection)

                    command.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 100).Value = cleanName
                    connection.Open()
                    If command.ExecuteNonQuery() = 0 Then
                        Throw New ApplicationException("ไม่พบแผนกที่ต้องการลบ")
                    End If
                End Using
            End Using

        Catch ex As ApplicationException
            Throw
        Catch ex As SqlException When ex.Number = 208
            Throw New ApplicationException(
                "ยังไม่พบตาราง dbo.Departments กรุณารันสคริปต์สร้างตารางใน SSMS ก่อน", ex)
        Catch ex As Exception
            Throw New ApplicationException("ลบแผนกไม่สำเร็จ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try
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

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "INSERT INTO dbo.Machines (DepartmentId, MachineName) " &
                    "SELECT DepartmentId, @MachineName FROM dbo.Departments WHERE DepartmentName = @DepartmentName;",
                    connection)

                    command.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 100).Value = cleanDept
                    command.Parameters.Add("@MachineName", SqlDbType.NVarChar, 100).Value = cleanMachine
                    connection.Open()

                    If command.ExecuteNonQuery() = 0 Then
                        Throw New ApplicationException($"ไม่พบแผนก '{cleanDept}' ในฐานข้อมูล")
                    End If
                End Using
            End Using

        Catch ex As ApplicationException
            Throw
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            Throw New ApplicationException($"มีเครื่อง '{cleanMachine}' ในแผนก '{cleanDept}' แล้ว", ex)
        Catch ex As SqlException When ex.Number = 208
            Throw New ApplicationException(
                "ยังไม่พบตาราง dbo.Machines กรุณาไปที่แท็บ 'การเชื่อมต่อฐานข้อมูล' → กด 'สร้างสคริปต์' เพื่อนำไปรันใน SSMS ก่อน", ex)
        Catch ex As Exception
            Throw New ApplicationException("เพิ่มเครื่องไม่สำเร็จ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try
    End Sub

    Public Sub DeleteMachine(departmentName As String, machineName As String) Implements IMasterDataRepository.DeleteMachine
        Dim cleanDept As String = If(departmentName, String.Empty).Trim()
        Dim cleanMachine As String = If(machineName, String.Empty).Trim()

        If String.IsNullOrWhiteSpace(cleanDept) OrElse String.IsNullOrWhiteSpace(cleanMachine) Then
            Throw New ArgumentException("กรุณาเลือกแผนกและเครื่องที่ต้องการลบก่อน")
        End If

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "DELETE m " &
                    "FROM dbo.Machines AS m " &
                    "INNER JOIN dbo.Departments AS d ON d.DepartmentId = m.DepartmentId " &
                    "WHERE d.DepartmentName = @DepartmentName AND m.MachineName = @MachineName;",
                    connection)

                    command.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 100).Value = cleanDept
                    command.Parameters.Add("@MachineName", SqlDbType.NVarChar, 100).Value = cleanMachine
                    connection.Open()

                    If command.ExecuteNonQuery() = 0 Then
                        Throw New ApplicationException("ไม่พบเครื่องที่ต้องการลบ")
                    End If
                End Using
            End Using

        Catch ex As ApplicationException
            Throw
        Catch ex As SqlException When ex.Number = 208
            Throw New ApplicationException(
                "ยังไม่พบตาราง dbo.Machines กรุณารันสคริปต์สร้างตารางใน SSMS ก่อน", ex)
        Catch ex As Exception
            Throw New ApplicationException("ลบเครื่องไม่สำเร็จ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try
    End Sub

End Class

