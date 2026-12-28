Imports System.Globalization
Imports System.IO
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication

        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Dim isAutoSend As Boolean = False
            Dim ruleId As String = Nothing

            For Each arg In e.CommandLine
                If String.Equals(arg, "--auto-send", StringComparison.OrdinalIgnoreCase) Then
                    isAutoSend = True
                ElseIf arg.StartsWith("--rule=", StringComparison.OrdinalIgnoreCase) Then
                    ruleId = arg.Substring("--rule=".Length).Trim()
                End If
            Next

            If Not isAutoSend Then Return

            e.Cancel = True
            RunHeadlessAutoSend(ruleId)
        End Sub

        Private Shared Sub RunHeadlessAutoSend(ruleId As String)
            Dim logPath As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Report-OutSource",
                "auto-send.log")

            Try
                WriteLog(logPath, $"START: เริ่มทำงานโหมด --auto-send (rule={If(String.IsNullOrEmpty(ruleId), "auto", ruleId)})")

                Dim settings As LineSettings = LineSettingsService.LoadSettings()
                If Not settings.AutoSendEnabled Then
                    WriteLog(logPath, "SKIP: ปิดใช้งานการส่งอัตโนมัติอยู่")
                    Return
                End If

                If String.IsNullOrWhiteSpace(settings.TargetId) OrElse
                   String.IsNullOrWhiteSpace(settings.ProtectedChannelAccessTokenBase64) Then
                    WriteLog(logPath, "SKIP: ยังไม่ได้ตั้งค่า LINE OA")
                    Return
                End If

                Dim matchedRule As AutoSendRule = Nothing
                If Not String.IsNullOrEmpty(ruleId) Then
                    For Each rule In settings.AutoSendRules
                        If String.Equals(rule.Id, ruleId, StringComparison.OrdinalIgnoreCase) Then
                            matchedRule = rule
                            Exit For
                        End If
                    Next

                    If matchedRule Is Nothing OrElse Not matchedRule.MatchesDate(Date.Today) Then
                        WriteLog(logPath, "SKIP: วันนี้ไม่ได้อยู่ในตารางส่งของช่วงเวลานี้")
                        Return
                    End If

                    Dim slotKey As String = LineSettingsService.BuildSlotKey(Date.Today, matchedRule)
                    If settings.LastAutoSentRuleKeys.Contains(slotKey, StringComparer.OrdinalIgnoreCase) Then
                        WriteLog(logPath, "SKIP: ช่วงเวลานี้ส่งไปแล้ววันนี้")
                        Return
                    End If
                Else
                    matchedRule = LineSettingsService.FindDueRule(settings, DateTime.Now)
                    If matchedRule Is Nothing Then
                        WriteLog(logPath, "SKIP: ยังไม่ถึงช่วงเวลาส่งหรือวันนี้ไม่ได้ตั้งส่ง")
                        Return
                    End If
                End If

                Dim targetReportDate As Date = Date.Today.AddDays(matchedRule.ReportDayOffset)
                Dim repository As IRepairReportRepository = RepositoryFactory.CreateRepairReportRepository()
                Dim reports As List(Of RepairReport) = repository.GetByDate(targetReportDate)

                Dim result = Task.Run(
                    Function() LineMessagingService.SendDailyReportAsync(targetReportDate, reports)).GetAwaiter().GetResult()

                If result.Success Then
                    LineSettingsService.MarkAutoSentSlot(Date.Today, matchedRule)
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
