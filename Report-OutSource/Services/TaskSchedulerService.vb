Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Security
Imports System.Text

Public Class TaskSchedulerService

    Public Const TaskNamePrefix As String = "Report-OutSource-AutoSendLine"

    Private Shared ReadOnly DayXmlNames As New Dictionary(Of Integer, String) From {
        {0, "Sunday"},
        {1, "Monday"},
        {2, "Tuesday"},
        {3, "Wednesday"},
        {4, "Thursday"},
        {5, "Friday"},
        {6, "Saturday"}
    }

    Private Shared Function GetExecutablePath() As String
        Dim exePath As String = Environment.ProcessPath
        If String.IsNullOrWhiteSpace(exePath) Then
            exePath = Application.ExecutablePath
        End If
        Return exePath
    End Function

    Private Shared Function ListRegisteredTaskNames() As List(Of String)
        Dim found As New List(Of String)()
        Try
            Dim psi As New ProcessStartInfo("schtasks.exe") With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True
            }
            psi.ArgumentList.Add("/Query")
            psi.ArgumentList.Add("/FO")
            psi.ArgumentList.Add("CSV")
            psi.ArgumentList.Add("/NH")

            Using proc As Process = Process.Start(psi)
                If proc Is Nothing Then Return found
                Dim output As String = proc.StandardOutput.ReadToEnd()
                proc.WaitForExit(8000)

                For Each rawLine In output.Split({ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)
                    Dim line As String = rawLine.Trim()
                    If Not line.StartsWith("""", StringComparison.Ordinal) Then Continue For

                    Dim endQuote As Integer = line.IndexOf(""""c, 1)
                    If endQuote <= 1 Then Continue For

                    Dim taskFullName As String = line.Substring(1, endQuote - 1).TrimStart("\"c)
                    If String.Equals(taskFullName, TaskNamePrefix, StringComparison.OrdinalIgnoreCase) OrElse
                       taskFullName.StartsWith(TaskNamePrefix & "-", StringComparison.OrdinalIgnoreCase) Then
                        If Not found.Contains(taskFullName, StringComparer.OrdinalIgnoreCase) Then
                            found.Add(taskFullName)
                        End If
                    End If
                Next
            End Using
        Catch
            ' คืนค่าว่างหาก query ไม่สำเร็จ
        End Try
        Return found
    End Function

    Public Shared Function IsTaskRegistered() As Boolean
        Return ListRegisteredTaskNames().Count > 0
    End Function

    Public Shared Function GetRegisteredTaskCount() As Integer
        Return ListRegisteredTaskNames().Count
    End Function

    Public Shared Function RemoveAllTasks() As (Success As Boolean, Message As String)
        Dim tasks As List(Of String) = ListRegisteredTaskNames()
        If tasks.Count = 0 Then
            Return (False, "ไม่พบงานที่ติดตั้งไว้ใน Windows Task Scheduler")
        End If

        Dim deletedCount As Integer = 0
        For Each taskName In tasks
            If DeleteSingleTask(taskName) Then
                deletedCount += 1
            End If
        Next

        If deletedCount > 0 Then
            Return (True, $"ยกเลิกงานส่ง LINE อัตโนมัติใน Windows Task Scheduler แล้ว ({deletedCount} รายการ)")
        End If
        Return (False, "ไม่สามารถยกเลิกงานใน Windows Task Scheduler ได้")
    End Function

    Private Shared Function DeleteSingleTask(taskName As String) As Boolean
        Try
            Dim psi As New ProcessStartInfo("schtasks.exe") With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True
            }
            psi.ArgumentList.Add("/Delete")
            psi.ArgumentList.Add("/F")
            psi.ArgumentList.Add("/TN")
            psi.ArgumentList.Add(taskName)

            Using proc As Process = Process.Start(psi)
                If proc Is Nothing Then Return False
                proc.WaitForExit(10000)
                Return proc.ExitCode = 0
            End Using
        Catch
            Return False
        End Try
    End Function

    Public Shared Function SyncScheduleTasks(rules As IEnumerable(Of AutoSendRule)) As (Success As Boolean, Message As String)
        Dim cleanRules As List(Of AutoSendRule) = LineSettingsService.NormalizeAutoSendRules(rules)
        RemoveAllTasks()

        If cleanRules.Count = 0 Then
            Return (False, "กรุณาเพิ่มช่วงวัน/เวลาอย่างน้อย 1 รายการก่อนติดตั้งงาน Windows")
        End If

        Dim exePath As String = GetExecutablePath()
        If String.IsNullOrWhiteSpace(exePath) OrElse Not File.Exists(exePath) Then
            Return (False, "ไม่พบไฟล์โปรแกรม (.exe) สำหรับตั้งค่า Windows Task Scheduler")
        End If

        Dim workingDir As String = Path.GetDirectoryName(exePath)
        Dim userId As String = If(
            String.IsNullOrWhiteSpace(Environment.UserDomainName),
            Environment.UserName,
            $"{Environment.UserDomainName}\{Environment.UserName}")

        Dim createdCount As Integer = 0
        Dim lastError As String = String.Empty

        For index As Integer = 0 To cleanRules.Count - 1
            Dim rule As AutoSendRule = cleanRules(index)
            Dim sendTime As TimeSpan
            If Not rule.TryGetSendTime(sendTime) Then Continue For

            Dim taskName As String = $"{TaskNamePrefix}-{index + 1}"
            Dim res = RegisterWeeklyRuleTask(taskName, rule, sendTime, exePath, workingDir, userId)
            If res.Success Then
                createdCount += 1
            Else
                lastError = res.Message
            End If
        Next

        If createdCount = cleanRules.Count Then
            Return (True, $"ติดตั้งงานส่ง LINE อัตโนมัติใน Windows สำเร็จ ({createdCount} ช่วงเวลา / รองรับโหมดแบตเตอรี่)")
        End If

        If createdCount > 0 Then
            Return (False, $"ติดตั้งได้ {createdCount}/{cleanRules.Count} ช่วงเวลา: {lastError}")
        End If

        Return (False, If(String.IsNullOrEmpty(lastError), "ติดตั้งงานใน Windows Task Scheduler ไม่สำเร็จ", lastError))
    End Function

    Private Shared Function RegisterWeeklyRuleTask(
        taskName As String,
        rule As AutoSendRule,
        sendTime As TimeSpan,
        exePath As String,
        workingDir As String,
        userId As String) As (Success As Boolean, Message As String)

        ' ให้ StartBoundary อยู่ในอนาคตเสมอ เพื่อไม่ให้ Windows Task Scheduler ยิงทันทีตอนกดบันทึก
        Dim candidateStart As DateTime = Date.Today.Add(sendTime)
        If candidateStart <= DateTime.Now Then
            candidateStart = candidateStart.AddDays(1)
        End If
        Dim startBoundary As String = candidateStart.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)

        Dim daysXml As New StringBuilder()
        For Each d In rule.DaysOfWeek
            Dim xmlDayName As String = Nothing
            If DayXmlNames.TryGetValue(d, xmlDayName) Then
                daysXml.AppendLine($"          <{xmlDayName} />")
            End If
        Next

        Dim argsText As String = $"--auto-send --rule={rule.Id}"

        Dim xmlContent As String =
$"<?xml version=""1.0"" encoding=""UTF-16""?>
<Task version=""1.2"" xmlns=""http://schemas.microsoft.com/windows/2004/02/mit/task"">
  <RegistrationInfo>
    <Description>{SecurityElement.Escape("Report-OutSource Auto LINE: " & rule.ToString())}</Description>
  </RegistrationInfo>
  <Triggers>
    <CalendarTrigger>
      <StartBoundary>{SecurityElement.Escape(startBoundary)}</StartBoundary>
      <Enabled>true</Enabled>
      <ScheduleByWeek>
        <DaysOfWeek>
{daysXml.ToString().TrimEnd()}
        </DaysOfWeek>
        <WeeksInterval>1</WeeksInterval>
      </ScheduleByWeek>
    </CalendarTrigger>
  </Triggers>
  <Principals>
    <Principal id=""Author"">
      <UserId>{SecurityElement.Escape(userId)}</UserId>
      <LogonType>InteractiveToken</LogonType>
      <RunLevel>LeastPrivilege</RunLevel>
    </Principal>
  </Principals>
  <Settings>
    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>
    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>
    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>
    <AllowHardTerminate>true</AllowHardTerminate>
    <StartWhenAvailable>false</StartWhenAvailable>
    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>
    <AllowStartOnDemand>true</AllowStartOnDemand>
    <Enabled>true</Enabled>
    <Hidden>false</Hidden>
    <ExecutionTimeLimit>PT10M</ExecutionTimeLimit>
    <Priority>7</Priority>
  </Settings>
  <Actions Context=""Author"">
    <Exec>
      <Command>{SecurityElement.Escape(exePath)}</Command>
      <Arguments>{SecurityElement.Escape(argsText)}</Arguments>
      <WorkingDirectory>{SecurityElement.Escape(workingDir)}</WorkingDirectory>
    </Exec>
  </Actions>
</Task>"

        Dim tempXmlPath As String = Path.Combine(Path.GetTempPath(), $"report-outsource-task-{Guid.NewGuid():N}.xml")

        Try
            File.WriteAllText(tempXmlPath, xmlContent, Encoding.Unicode)

            Dim psi As New ProcessStartInfo("schtasks.exe") With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True
            }
            psi.ArgumentList.Add("/Create")
            psi.ArgumentList.Add("/F")
            psi.ArgumentList.Add("/TN")
            psi.ArgumentList.Add(taskName)
            psi.ArgumentList.Add("/XML")
            psi.ArgumentList.Add(tempXmlPath)

            Using proc As Process = Process.Start(psi)
                If proc Is Nothing Then
                    Return (False, "ไม่สามารถเรียก schtasks.exe ได้")
                End If
                Dim stderr As String = proc.StandardError.ReadToEnd().Trim()
                proc.WaitForExit(10000)

                If proc.ExitCode = 0 Then
                    Return (True, "OK")
                End If

                Return (False, If(String.IsNullOrEmpty(stderr),
                                  "ติดตั้งงานใน Windows Task Scheduler ไม่สำเร็จ",
                                  stderr))
            End Using

        Catch ex As Exception
            Return (False, ex.Message)
        Finally
            Try
                If File.Exists(tempXmlPath) Then File.Delete(tempXmlPath)
            Catch
            End Try
        End Try
    End Function

End Class
