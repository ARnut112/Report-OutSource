Imports System.Globalization

Public Class LineSettingsForm

    Private _loadedProtectedTokenBase64 As String = String.Empty
    Private _loadedLastAutoSentDate As String = String.Empty
    Private _loadedAutoSendTime As String = String.Empty
    Private _loadedAutoSendReportDayOffset As Integer = 0

    Private Sub LineSettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSettingsPath.Text = "ไฟล์ตั้งค่า: " & LineSettingsService.SettingsFilePath

        Dim loadError As String = String.Empty
        Dim settings As LineSettings = LineSettingsService.TryLoadSettings(loadError)

        txtTargetId.Text = settings.TargetId
        _loadedProtectedTokenBase64 = settings.ProtectedChannelAccessTokenBase64
        _loadedLastAutoSentDate = settings.LastAutoSentDate
        _loadedAutoSendTime = settings.AutoSendTime
        _loadedAutoSendReportDayOffset = settings.AutoSendReportDayOffset
        txtExcelExportFolder.Text = settings.ExcelExportFolder
        txtCloudFolderUrl.Text = settings.CloudFolderUrl

        chkAutoSendEnabled.Checked = settings.AutoSendEnabled
        Dim scheduledTime As TimeSpan
        If TimeSpan.TryParseExact(settings.AutoSendTime, "hh\:mm", CultureInfo.InvariantCulture, scheduledTime) Then
            dtpAutoSendTime.Value = Date.Today.Add(scheduledTime)
        Else
            dtpAutoSendTime.Value = Date.Today.AddHours(7)
        End If

        cmbAutoSendTarget.SelectedIndex = If(settings.AutoSendReportDayOffset = -1, 1, 0)
        UpdateAutoSendControls()
        UpdateLastAutoSentLabel(_loadedLastAutoSentDate)
        RefreshTaskStatusLabel()

        If Not String.IsNullOrEmpty(loadError) Then
            lblTestStatus.ForeColor = Color.DarkOrange
            lblTestStatus.Text = loadError
        ElseIf Not LineSettingsService.HasSavedSettings() Then
            lblTestStatus.ForeColor = Color.DimGray
            lblTestStatus.Text = "ยังไม่ได้ตั้งค่า LINE OA"
        ElseIf Not String.IsNullOrEmpty(_loadedProtectedTokenBase64) Then
            lblTestStatus.ForeColor = Color.DimGray
            lblTestStatus.Text = "มี Token ที่บันทึกไว้แล้ว (เว้นว่างได้หากไม่ต้องการเปลี่ยน)"
        End If
    End Sub

    Private Sub RefreshTaskStatusLabel()
        If TaskSchedulerService.IsTaskRegistered() Then
            lblTaskStatus.ForeColor = Color.DarkGreen
            lblTaskStatus.Text = "Task Scheduler: ติดตั้งแล้ว"
        Else
            lblTaskStatus.ForeColor = Color.DimGray
            lblTaskStatus.Text = "Task Scheduler: ยังไม่ได้ตั้ง"
        End If
    End Sub

    Private Sub UpdateLastAutoSentLabel(lastSentKey As String)
        Dim parsed As Date
        If Date.TryParseExact(lastSentKey, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, parsed) Then
            lblLastAutoSent.Text = "ส่งอัตโนมัติล่าสุด: " & parsed.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("th-TH"))
        Else
            lblLastAutoSent.Text = "ส่งอัตโนมัติล่าสุด: ยังไม่เคยส่ง"
        End If
    End Sub

    Private Sub UpdateAutoSendControls()
        Dim enabled As Boolean = chkAutoSendEnabled.Checked
        dtpAutoSendTime.Enabled = enabled
        cmbAutoSendTarget.Enabled = enabled
    End Sub

    Private Sub chkAutoSendEnabled_CheckedChanged(sender As Object, e As EventArgs) Handles chkAutoSendEnabled.CheckedChanged
        UpdateAutoSendControls()
    End Sub

    Private Sub btnBrowseFolder_Click(sender As Object, e As EventArgs) Handles btnBrowseFolder.Click
        Using dialog As New FolderBrowserDialog()
            dialog.Description = "เลือกโฟลเดอร์ Google Drive หรือ OneDrive ที่ซิงค์กับเครื่อง"
            dialog.UseDescriptionForTitle = True
            If Not String.IsNullOrWhiteSpace(txtExcelExportFolder.Text) AndAlso IO.Directory.Exists(txtExcelExportFolder.Text) Then
                dialog.SelectedPath = txtExcelExportFolder.Text
            End If

            If dialog.ShowDialog(Me) = DialogResult.OK Then
                txtExcelExportFolder.Text = dialog.SelectedPath
            End If
        End Using
    End Sub

    Private Function ResolveTokenForAction() As String
        If Not String.IsNullOrWhiteSpace(txtChannelAccessToken.Text) Then
            Return txtChannelAccessToken.Text.Trim()
        End If

        If Not String.IsNullOrEmpty(_loadedProtectedTokenBase64) Then
            Return LineSettingsService.UnprotectToken(_loadedProtectedTokenBase64)
        End If

        Return String.Empty
    End Function

    Private Function SaveCurrentSettings() As Boolean
        Dim plainToken As String = ResolveTokenForAction()
        Dim newAutoSendTime As String = dtpAutoSendTime.Value.ToString("HH:mm", CultureInfo.InvariantCulture)
        Dim newOffset As Integer = If(cmbAutoSendTarget.SelectedIndex = 1, -1, 0)
        Dim scheduleChanged As Boolean =
            Not String.Equals(newAutoSendTime, _loadedAutoSendTime, StringComparison.Ordinal) OrElse
            newOffset <> _loadedAutoSendReportDayOffset

        Dim settings As New LineSettings With {
            .TargetId = txtTargetId.Text.Trim(),
            .AutoSendEnabled = chkAutoSendEnabled.Checked,
            .AutoSendTime = newAutoSendTime,
            .AutoSendReportDayOffset = newOffset,
            .LastAutoSentDate = If(scheduleChanged, String.Empty, _loadedLastAutoSentDate),
            .ExcelExportFolder = txtExcelExportFolder.Text.Trim(),
            .CloudFolderUrl = txtCloudFolderUrl.Text.Trim()
        }

        LineSettingsService.SaveSettings(settings, plainToken)
        _loadedProtectedTokenBase64 = LineSettingsService.ProtectToken(plainToken)
        _loadedAutoSendTime = settings.AutoSendTime
        _loadedAutoSendReportDayOffset = settings.AutoSendReportDayOffset
        _loadedLastAutoSentDate = settings.LastAutoSentDate
        UpdateLastAutoSentLabel(_loadedLastAutoSentDate)
        Return True
    End Function

    Private Async Sub btnTestSend_Click(sender As Object, e As EventArgs) Handles btnTestSend.Click
        btnTestSend.Enabled = False
        btnSave.Enabled = False
        lblTestStatus.ForeColor = Color.DimGray
        lblTestStatus.Text = "กำลังทดสอบส่งข้อความเข้า LINE..."

        Try
            Dim plainToken As String = ResolveTokenForAction()
            Dim result = Await LineMessagingService.SendTestMessageAsync(txtTargetId.Text, plainToken)

            lblTestStatus.ForeColor = If(result.Success, Color.DarkGreen, Color.Firebrick)
            lblTestStatus.Text = result.Message

        Catch ex As Exception
            lblTestStatus.ForeColor = Color.Firebrick
            lblTestStatus.Text = ex.Message
        Finally
            btnTestSend.Enabled = True
            btnSave.Enabled = True
        End Try
    End Sub

    Private Sub btnRegisterTask_Click(sender As Object, e As EventArgs) Handles btnRegisterTask.Click
        Try
            SaveCurrentSettings()
            Dim result = TaskSchedulerService.RegisterDailyTask(dtpAutoSendTime.Value.TimeOfDay)
            RefreshTaskStatusLabel()

            MessageBox.Show(result.Message,
                            If(result.Success, "ตั้งค่าสำเร็จ", "ตั้งค่าไม่สำเร็จ"),
                            MessageBoxButtons.OK,
                            If(result.Success, MessageBoxIcon.Information, MessageBoxIcon.Warning))
        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "ไม่สามารถติดตั้งงาน Windows ได้",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnRemoveTask_Click(sender As Object, e As EventArgs) Handles btnRemoveTask.Click
        Dim result = TaskSchedulerService.RemoveDailyTask()
        RefreshTaskStatusLabel()

        MessageBox.Show(result.Message,
                        If(result.Success, "ยกเลิกสำเร็จ", "แจ้งเตือน"),
                        MessageBoxButtons.OK,
                        If(result.Success, MessageBoxIcon.Information, MessageBoxIcon.Warning))
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            SaveCurrentSettings()

            Dim extraMessage As String = String.Empty
            If TaskSchedulerService.IsTaskRegistered() Then
                If chkAutoSendEnabled.Checked Then
                    Dim syncResult = TaskSchedulerService.RegisterDailyTask(dtpAutoSendTime.Value.TimeOfDay)
                    extraMessage = Environment.NewLine & syncResult.Message
                Else
                    Dim removeResult = TaskSchedulerService.RemoveDailyTask()
                    extraMessage = Environment.NewLine & removeResult.Message
                End If
                RefreshTaskStatusLabel()
            End If

            MessageBox.Show("บันทึกการตั้งค่า LINE OA เรียบร้อยแล้ว" & extraMessage,
                            "บันทึกสำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            DialogResult = DialogResult.OK
            Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "บันทึกการตั้งค่าไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

End Class
