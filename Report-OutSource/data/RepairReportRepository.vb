Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class RepairReportRepository


    Public Sub Update(report As RepairReport)
        If report Is Nothing Then
            Throw New ArgumentNullException(NameOf(report), "ไม่พบข้อมูลรายการแจ้งซ่อม")
        End If

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                "UPDATE dbo.RepairReports SET " &
                "ReportDate = @ReportDate, ReportTime = @ReportTime, " &
                "Department = @Department, Machine = @Machine, " &
                "Symptom = @Symptom, DurationMinutes = @DurationMinutes, " &
                "Resolution = @Resolution " &
                "WHERE RepairReportId = @RepairReportId;", connection)

                    command.Parameters.Add("@ReportDate", SqlDbType.Date).Value = report.ReportDate.Date
                    command.Parameters.Add("@ReportTime", SqlDbType.Time).Value = report.ReportTime
                    command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = report.Department
                    command.Parameters.Add("@Machine", SqlDbType.NVarChar, 100).Value = report.Machine
                    command.Parameters.Add("@Symptom", SqlDbType.NVarChar, 1000).Value = report.Symptom
                    command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value = report.DurationMinutes
                    command.Parameters.Add("@Resolution", SqlDbType.NVarChar, 1000).Value = report.Resolution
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

    Public Function GetByDate(reportDate As Date) As List(Of RepairReport)
        Dim reports As New List(Of RepairReport)()

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "SELECT RepairReportId, ReportDate, ReportTime, Department, Machine, " &
                    "Symptom, DurationMinutes, Resolution " &
                    "FROM dbo.RepairReports " &
                    "WHERE ReportDate = @ReportDate " &
                    "ORDER BY ReportTime, RepairReportId;", connection)

                    command.Parameters.Add("@ReportDate", SqlDbType.Date).Value = reportDate.Date
                    connection.Open()

                    Using reader As SqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            reports.Add(New RepairReport With {
                                .RepairReportId = reader.GetInt32(reader.GetOrdinal("RepairReportId")),
                                .ReportDate = reader.GetDateTime(reader.GetOrdinal("ReportDate")),
                                .ReportTime = CType(reader("ReportTime"), TimeSpan),
                                .Department = reader("Department").ToString(),
                                .Machine = reader("Machine").ToString(),
                                .Symptom = reader("Symptom").ToString(),
                                .DurationMinutes = reader.GetInt32(reader.GetOrdinal("DurationMinutes")),
                                .Resolution = reader("Resolution").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Throw New ApplicationException(
                "ไม่สามารถโหลดรายการแจ้งซ่อมได้ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล", ex)
        End Try

        Return reports
    End Function

    Public Sub Add(report As RepairReport)
        If report Is Nothing Then
            Throw New ArgumentNullException(NameOf(report), "ไม่พบข้อมูลรายการแจ้งซ่อม")
        End If

        Try
            Using connection As SqlConnection = DbConnection.CreateConnection()
                Using command As New SqlCommand(
                    "INSERT INTO dbo.RepairReports " &
                    "(ReportDate, ReportTime, Department, Machine, Symptom, DurationMinutes, Resolution) " &
                    "VALUES (@ReportDate, @ReportTime, @Department, @Machine, @Symptom, @DurationMinutes, @Resolution);",
                    connection)

                    command.Parameters.Add("@ReportDate", SqlDbType.Date).Value = report.ReportDate.Date
                    command.Parameters.Add("@ReportTime", SqlDbType.Time).Value = report.ReportTime
                    command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = report.Department
                    command.Parameters.Add("@Machine", SqlDbType.NVarChar, 100).Value = report.Machine
                    command.Parameters.Add("@Symptom", SqlDbType.NVarChar, 1000).Value = report.Symptom
                    command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value = report.DurationMinutes
                    command.Parameters.Add("@Resolution", SqlDbType.NVarChar, 1000).Value = report.Resolution

                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Throw New ApplicationException(
                "บันทึกรายการแจ้งซ่อมไม่สำเร็จ กรุณาตรวจสอบข้อมูลและการเชื่อมต่อฐานข้อมูล", ex)
        End Try
    End Sub

    Public Sub Delete(repairReportId As Integer)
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