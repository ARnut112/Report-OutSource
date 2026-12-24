Imports System.Globalization
Imports System.IO
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication

        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Dim isAutoSend As Boolean = False
            For Each arg In e.CommandLine
                If String.Equals(arg, "--auto-send", StringComparison.OrdinalIgnoreCase) Then
                    isAutoSend = True
                    Exit For
                End If
            Next

            If Not isAutoSend Then Return

            e.Cancel = True
            RunHeadlessAutoSend()
        End Sub

        Private Shared Sub RunHeadlessAutoSend()
            Dim logPath As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Report-OutSource",
                "auto-send.log")

            Try
                WriteLog(logPath, "START: เริ่มทำงานโหมด --auto-send")

                Dim settings As LineSettings = LineSettingsService.LoadSettings()
                If String.IsNullOrWhiteSpace(settings.TargetId) OrElse
                   String.IsNullOrWhiteSpace(settings.ProtectedChannelAccessTokenBase64) Then
                    WriteLog(logPath, "SKIP: ยังไม่ได้ตั้งค่า LINE OA")
                    Return
                End If

                Dim targetReportDate As Date = Date.Today.AddDays(settings.AutoSendReportDayOffset)
                Dim repository As New RepairReportRepository()
                Dim reports As List(Of RepairReport) = repository.GetByDate(targetReportDate)

                Dim result = Task.Run(
                    Function() LineMessagingService.SendDailyReportAsync(targetReportDate, reports)).GetAwaiter().GetResult()

                If result.Success Then
                    LineSettingsService.MarkAutoSent(Date.Today)
                    WriteLog(logPath, $"OK: ส่งรายงานวันที่ {targetReportDate:yyyy-MM-dd} ({reports.Count} รายการ) - {result.Message}")
                Else
                    WriteLog(logPath, $"FAIL: {result.Message}")
                End If

            Catch ex As Exception
                WriteLog(logPath, $"ERROR: {ex.Message}")
            End Try
        End Sub

        Private Shared Sub WriteLog(logPath As String, message As String)
            Try
                Dim dir As String = Path.GetDirectoryName(logPath)
                If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                    Directory.CreateDirectory(dir)
                End If
                Dim line As String =
                    $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} {message}{Environment.NewLine}"
                File.AppendAllText(logPath, line)
            Catch
                ' ไม่ต้องขัดขวางการปิดโปรเซสหากเขียน log ไม่ได้
            End Try
        End Sub

    End Class
End Namespace
