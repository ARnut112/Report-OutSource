Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Security
Imports System.Text

Public Class TaskSchedulerService

    Public Const TaskName As String = "Report-OutSource-AutoSendLine"

    Private Shared Function GetExecutablePath() As String
        Dim exePath As String = Environment.ProcessPath
        If String.IsNullOrWhiteSpace(exePath) Then
            exePath = Application.ExecutablePath
        End If
        Return exePath
    End Function

    Public Shared Function IsTaskRegistered() As Boolean
        Try
            Dim psi As New ProcessStartInfo("schtasks.exe") With {
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True
            }
            psi.ArgumentList.Add("/Query")
            psi.ArgumentList.Add("/TN")
            psi.ArgumentList.Add(TaskName)

            Using proc As Process = Process.Start(psi)
                If proc Is Nothing Then Return False
                proc.WaitForExit(5000)
                Return proc.ExitCode = 0
            End Using
        Catch
            Return False
        End Try
    End Function

    Public Shared Function RegisterDailyTask(sendTime As TimeSpan) As (Success As Boolean, Message As String)
        Dim exePath As String = GetExecutablePath()
        If String.IsNullOrWhiteSpace(exePath) OrElse Not File.Exists(exePath) Then
            Return (False, "ไม่พบไฟล์โปรแกรม (.exe) สำหรับตั้งค่า Windows Task Scheduler")
        End If

        Dim workingDir As String = Path.GetDirectoryName(exePath)
        Dim timeText As String = sendTime.ToString("hh\:mm", CultureInfo.InvariantCulture)
        Dim startBoundary As String = Date.Today.Add(sendTime).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)

        Dim userId As String = If(
            String.IsNullOrWhiteSpace(Environment.UserDomainName),
            Environment.UserName,
            $"{Environment.UserDomainName}\{Environment.UserName}")

        Dim xmlContent As String =
$"<?xml version=""1.0"" encoding=""UTF-16""?>
<Task version=""1.2"" xmlns=""http://schemas.microsoft.com/windows/2004/02/mit/task"">
  <RegistrationInfo>
    <Description>Report-OutSource automated daily LINE report sender</Description>
  </RegistrationInfo>
  <Triggers>
    <CalendarTrigger>
      <StartBoundary>{SecurityElement.Escape(startBoundary)}</StartBoundary>
      <Enabled>true</Enabled>
      <ScheduleByDay>
        <DaysInterval>1</DaysInterval>
      </ScheduleByDay>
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
    <StartWhenAvailable>true</StartWhenAvailable>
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
      <Arguments>--auto-send</Arguments>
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
            psi.ArgumentList.Add(TaskName)
            psi.ArgumentList.Add("/XML")
            psi.ArgumentList.Add(tempXmlPath)

            Using proc As Process = Process.Start(psi)
                If proc Is Nothing Then
                    Return (False, "ไม่สามารถเรียก schtasks.exe ได้")
                End If
                Dim stderr As String = proc.StandardError.ReadToEnd().Trim()
                proc.WaitForExit(10000)

                If proc.ExitCode = 0 Then
                    Return (True, $"ติดตั้งงานส่ง LINE อัตโนมัติใน Windows สำเร็จ (ทุกวันเวลา {timeText} น. / รองรับโหมดแบตเตอรี่)")
                End If

                Return (False, If(String.IsNullOrEmpty(stderr),
                                  "ติดตั้งงานใน Windows Task Scheduler ไม่สำเร็จ",
                                  "ติดตั้งงานไม่สำเร็จ: " & stderr))
            End Using

        Catch ex As Exception
            Return (False, "ไม่สามารถตั้งค่า Windows Task Scheduler ได้: " & ex.Message)
        Finally
            Try
                If File.Exists(tempXmlPath) Then File.Delete(tempXmlPath)
            Catch
            End Try
        End Try
    End Function

    Public Shared Function RemoveDailyTask() As (Success As Boolean, Message As String)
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
            psi.ArgumentList.Add(TaskName)

            Using proc As Process = Process.Start(psi)
                If proc Is Nothing Then
                    Return (False, "ไม่สามารถเรียก schtasks.exe ได้")
                End If
                proc.WaitForExit(10000)
                If proc.ExitCode = 0 Then
                    Return (True, "ยกเลิกงานส่ง LINE อัตโนมัติใน Windows Task Scheduler แล้ว")
                End If
                Return (False, "ไม่พบงานที่ติดตั้งไว้ หรือไม่สามารถยกเลิกได้")
            End Using

        Catch ex As Exception
            Return (False, "ไม่สามารถยกเลิกงานใน Windows Task Scheduler ได้: " & ex.Message)
        End Try
    End Function

End Class
