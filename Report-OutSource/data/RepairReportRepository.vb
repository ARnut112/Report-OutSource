Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class RepairReportRepository
    Implements IRepairReportRepository

    Public Sub Update(report As RepairReport) Implements IRepairReportRepository.Update
        If report Is Nothing Then
            Throw New ArgumentNullException(NameOf(report), "ไม่พบข้อมูลรายการแจ้งซ่อม")
        End If

        If report.RepairReportId <= 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(report), "รหัสรายการแจ้งซ่อมไม่ถูกต้อง")
        End If

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                "UPDATE dbo.RepairReports SET " &
                "ReportDate = @ReportDate, ReportTime = @ReportTime, " &
                "Department = @Department, Machine = @Machine, " &
                "Symptom = @Symptom, DurationMinutes = @DurationMinutes, " &
                "Resolution = @Resolution, Status = @Status " &
                "WHERE RepairReportId = @RepairReportId;", connection)

                    command.Parameters.Add("@ReportDate", SqlDbType.Date).Value = report.ReportDate.Date
                    command.Parameters.Add("@ReportTime", SqlDbType.Time).Value = report.ReportTime
                    command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = If(report.Department, String.Empty)
                    command.Parameters.Add("@Machine", SqlDbType.NVarChar, 100).Value = If(report.Machine, String.Empty)
                    command.Parameters.Add("@Symptom", SqlDbType.NVarChar, 1000).Value = If(report.Symptom, String.Empty)
                    command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value = report.DurationMinutes
                    command.Parameters.Add("@Resolution", SqlDbType.NVarChar, 1000).Value = If(report.Resolution, String.Empty)
                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status.Trim())
                    command.Parameters.Add("@RepairReportId", SqlDbType.Int).Value = report.RepairReportId

                    connection.Open()

                    If command.ExecuteNonQuery() = 0 Then
                        Throw New ApplicationException("ไม่พบรายการแจ้งซ่อมที่ต้องการแก้ไข")
                    End If
                End Using
            End Using

        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("แก้ไขรายการแจ้งซ่อมไม่สำเร็จ", ex)
        End Try
    End Sub

    Public Function GetByDate(reportDate As Date) As List(Of RepairReport) Implements IRepairReportRepository.GetByDate
        Dim reports As New List(Of RepairReport)()

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "SELECT RepairReportId, ReportDate, ReportTime, Department, Machine, " &
                    "Symptom, DurationMinutes, Resolution, Status " &
                    "FROM dbo.RepairReports " &
                    "WHERE ReportDate = @ReportDate " &
                    "ORDER BY ReportTime, RepairReportId;", connection)

                    command.Parameters.Add("@ReportDate", SqlDbType.Date).Value = reportDate.Date
                    connection.Open()

                    Using reader As SqlDataReader = command.ExecuteReader()
                        reports = ReadReports(reader)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Throw New ApplicationException(
                "ไม่สามารถโหลดรายการแจ้งซ่อมได้ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try

        Return reports
    End Function

    Private Shared Function ReadReports(reader As SqlDataReader) As List(Of RepairReport)
        Dim reports As New List(Of RepairReport)()
        Dim idOrd As Integer = reader.GetOrdinal("RepairReportId")
        Dim dateOrd As Integer = reader.GetOrdinal("ReportDate")
        Dim timeOrd As Integer = reader.GetOrdinal("ReportTime")
        Dim deptOrd As Integer = reader.GetOrdinal("Department")
        Dim machineOrd As Integer = reader.GetOrdinal("Machine")
        Dim symptomOrd As Integer = reader.GetOrdinal("Symptom")
        Dim durationOrd As Integer = reader.GetOrdinal("DurationMinutes")
        Dim resolutionOrd As Integer = reader.GetOrdinal("Resolution")
        Dim statusOrd As Integer = reader.GetOrdinal("Status")

        While reader.Read()
            reports.Add(New RepairReport With {
                .RepairReportId = reader.GetInt32(idOrd),
                .ReportDate = reader.GetDateTime(dateOrd),
                .ReportTime = If(reader.IsDBNull(timeOrd), TimeSpan.Zero, reader.GetTimeSpan(timeOrd)),
                .Department = If(reader.IsDBNull(deptOrd), String.Empty, reader.GetString(deptOrd)),
                .Machine = If(reader.IsDBNull(machineOrd), String.Empty, reader.GetString(machineOrd)),
                .Symptom = If(reader.IsDBNull(symptomOrd), String.Empty, reader.GetString(symptomOrd)),
                .DurationMinutes = If(reader.IsDBNull(durationOrd), 0, reader.GetInt32(durationOrd)),
                .Resolution = If(reader.IsDBNull(resolutionOrd), String.Empty, reader.GetString(resolutionOrd)),
                .Status = If(reader.IsDBNull(statusOrd), "รับแจ้ง", reader.GetString(statusOrd))
            })
        End While

        Return reports
    End Function

    Public Function GetByDateRange(
        startDate As Date?,
        endDate As Date?,
        Optional department As String = Nothing,
        Optional status As String = Nothing) As List(Of RepairReport) Implements IRepairReportRepository.GetByDateRange

        Dim reports As New List(Of RepairReport)()
        Dim sql As New System.Text.StringBuilder()
        sql.Append("SELECT RepairReportId, ReportDate, ReportTime, Department, Machine, ")
        sql.Append("Symptom, DurationMinutes, Resolution, Status ")
        sql.Append("FROM dbo.RepairReports WHERE 1 = 1 ")

        If startDate.HasValue Then
            sql.Append("AND ReportDate >= @StartDate ")
        End If
        If endDate.HasValue Then
            sql.Append("AND ReportDate <= @EndDate ")
        End If
        If Not String.IsNullOrWhiteSpace(department) Then
            sql.Append("AND Department = @Department ")
        End If
        If Not String.IsNullOrWhiteSpace(status) Then
            sql.Append("AND Status = @Status ")
        End If

        sql.Append("ORDER BY ReportDate DESC, ReportTime DESC, RepairReportId DESC;")

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(sql.ToString(), connection)
                    If startDate.HasValue Then
                        command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Value.Date
                    End If
                    If endDate.HasValue Then
                        command.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate.Value.Date
                    End If
                    If Not String.IsNullOrWhiteSpace(department) Then
                        command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = department.Trim()
                    End If
                    If Not String.IsNullOrWhiteSpace(status) Then
                        command.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = status.Trim()
                    End If

                    connection.Open()
                    Using reader As SqlDataReader = command.ExecuteReader()
                        reports = ReadReports(reader)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Throw New ApplicationException(
                "ไม่สามารถโหลดรายงานตามช่วงวันที่ได้ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try

        Return reports
    End Function

    Public Sub Add(report As RepairReport) Implements IRepairReportRepository.Add
        If report Is Nothing Then
            Throw New ArgumentNullException(NameOf(report), "ไม่พบข้อมูลรายการแจ้งซ่อม")
        End If

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "INSERT INTO dbo.RepairReports " &
                    "(ReportDate, ReportTime, Department, Machine, Symptom, DurationMinutes, Resolution, Status) " &
                    "VALUES (@ReportDate, @ReportTime, @Department, @Machine, @Symptom, @DurationMinutes, @Resolution, @Status);",
                    connection)

                    command.Parameters.Add("@ReportDate", SqlDbType.Date).Value = report.ReportDate.Date
                    command.Parameters.Add("@ReportTime", SqlDbType.Time).Value = report.ReportTime
                    command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = If(report.Department, String.Empty)
                    command.Parameters.Add("@Machine", SqlDbType.NVarChar, 100).Value = If(report.Machine, String.Empty)
                    command.Parameters.Add("@Symptom", SqlDbType.NVarChar, 1000).Value = If(report.Symptom, String.Empty)
                    command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value = report.DurationMinutes
                    command.Parameters.Add("@Resolution", SqlDbType.NVarChar, 1000).Value = If(report.Resolution, String.Empty)
                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status.Trim())

                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Throw New ApplicationException(
                "บันทึกรายการแจ้งซ่อมไม่สำเร็จ กรุณาตรวจสอบข้อมูลและการเชื่อมต่อฐานข้อมูล", ex)
        End Try
    End Sub

    Public Sub Delete(repairReportId As Integer) Implements IRepairReportRepository.Delete
        If repairReportId <= 0 Then
            Throw New ArgumentOutOfRangeException(
                NameOf(repairReportId), "รหัสรายการแจ้งซ่อมไม่ถูกต้อง")
        End If

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "DELETE FROM dbo.RepairReports WHERE RepairReportId = @RepairReportId;",
                    connection)

                    command.Parameters.Add("@RepairReportId", SqlDbType.Int).Value = repairReportId

                    connection.Open()
                    Dim affectedRows As Integer = command.ExecuteNonQuery()

                    If affectedRows = 0 Then
                        Throw New ApplicationException("ไม่พบรายการแจ้งซ่อมที่ต้องการลบ")
                    End If
                End Using
            End Using

        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException(
                "ลบรายการแจ้งซ่อมไม่สำเร็จ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try
    End Sub

End Class