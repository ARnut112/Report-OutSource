Imports System.Globalization

Public Class LineSettingsForm

    Private _loadedProtectedTokenBase64 As String = String.Empty
    Private _loadedLastAutoSentDate As String = String.Empty
    Private _loadedLastAutoSentRuleKeys As New List(Of String)()

    Private Sub LineSettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSettingsPath.Text = "ไฟล์ตั้งค่า: " & LineSettingsService.SettingsFilePath

        Dim loadError As String = String.Empty
        Dim settings As LineSettings = LineSettingsService.TryLoadSettings(loadError)

        txtTargetId.Text = settings.TargetId
        _loadedProtectedTokenBase64 = settings.ProtectedChannelAccessTokenBase64
        _loadedLastAutoSentDate = settings.LastAutoSentDate
        _loadedLastAutoSentRuleKeys = LineSettingsService.NormalizeSlotKeys(settings.LastAutoSentRuleKeys)
        txtExcelExportFolder.Text = settings.ExcelExportFolder
        txtCloudFolderUrl.Text = settings.CloudFolderUrl

        chkAutoSendEnabled.Checked = settings.AutoSendEnabled
        dtpAutoSendTime.Value = Date.Today.AddHours(7)
        cmbAutoSendTarget.SelectedIndex = 0

        lstAutoSendRules.Items.Clear()
        For Each rule In settings.AutoSendRules
            lstAutoSendRules.Items.Add(rule)
        Next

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
        Dim count As Integer = TaskSchedulerService.GetRegisteredTaskCount()
        If count > 0 Then
            lblTaskStatus.ForeColor = Color.DarkGreen
            lblTaskStatus.Text = $"Task Scheduler: ติดตั้งแล้ว ({count} ช่วง)"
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
        chkMon.Enabled = enabled
        chkTue.Enabled = enabled
        chkWed.Enabled = enabled
        chkThu.Enabled = enabled
        chkFri.Enabled = enabled
        chkSat.Enabled = enabled
        chkSun.Enabled = enabled
        dtpAutoSendTime.Enabled = enabled
        cmbAutoSendTarget.Enabled = enabled
        btnAddRule.Enabled = enabled
        lstAutoSendRules.Enabled = enabled
        btnRemoveRule.Enabled = enabled
    End Sub

    Private Sub chkAutoSendEnabled_CheckedChanged(sender As Object, e As EventArgs) Handles chkAutoSendEnabled.CheckedChanged
        UpdateAutoSendControls()
    End Sub

    Private Function GetCheckedDays() As List(Of Integer)
        Dim days As New List(Of Integer)()
        If chkMon.Checked Then days.Add(1)
        If chkTue.Checked Then days.Add(2)
        If chkWed.Checked Then days.Add(3)
        If chkThu.Checked Then days.Add(4)
        If chkFri.Checked Then days.Add(5)
        If chkSat.Checked Then days.Add(6)
        If chkSun.Checked Then days.Add(0)
        Return days
    End Function

    Private Sub ClearDayCheckBoxes()
        chkMon.Checked = False
        chkTue.Checked = False
        chkWed.Checked = False
        chkThu.Checked = False
        chkFri.Checked = False
        chkSat.Checked = False
        chkSun.Checked = False
    End Sub

    Private Function GetRulesFromListBox() As List(Of AutoSendRule)
        Dim rules As New List(Of AutoSendRule)()
        For Each item In lstAutoSendRules.Items
            Dim rule = TryCast(item, AutoSendRule)
            If rule IsNot Nothing Then
                rules.Add(rule)
            End If
        Next
        Return rules
    End Function

    Private Sub btnAddRule_Click(sender As Object, e As EventArgs) Handles btnAddRule.Click
        Dim selectedDays As List(Of Integer) = GetCheckedDays()
        If selectedDays.Count = 0 Then
            MessageBox.Show("กรุณาเลือกอย่างน้อย 1 วันก่อนกดเพิ่มช่วงเวลา",
                            "ยังไม่ได้เลือกวัน",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        Dim newRule As New AutoSendRule With {
            .Id = Guid.NewGuid().ToString("N"),
            .DaysOfWeek = selectedDays,
            .SendTime = dtpAutoSendTime.Value.ToString("HH:mm", CultureInfo.InvariantCulture),
            .ReportDayOffset = If(cmbAutoSendTarget.SelectedIndex = 1, -1, 0)
        }

        lstAutoSendRules.Items.Add(newRule)
        ClearDayCheckBoxes()
    End Sub

    Private Sub btnRemoveRule_Click(sender As Object, e As EventArgs) Handles btnRemoveRule.Click
        If lstAutoSendRules.SelectedIndex < 0 Then
            MessageBox.Show("กรุณาเลือกช่วงเวลาในรายการที่ต้องการลบก่อน",
                            "ยังไม่ได้เลือกรายการ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        lstAutoSendRules.Items.RemoveAt(lstAutoSendRules.SelectedIndex)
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

    Private Function SaveCurrentSettings() As LineSettings
        Dim plainToken As String = ResolveTokenForAction()
        Dim rules As List(Of AutoSendRule) = GetRulesFromListBox()

        Dim settings As New LineSettings With {
            .TargetId = txtTargetId.Text.Trim(),
            .AutoSendEnabled = chkAutoSendEnabled.Checked,
            .LastAutoSentDate = _loadedLastAutoSentDate,
            .AutoSendRules = rules,
            .LastAutoSentRuleKeys = _loadedLastAutoSentRuleKeys,
            .ExcelExportFolder = txtExcelExportFolder.Text.Trim(),
            .CloudFolderUrl = txtCloudFolderUrl.Text.Trim()
        }

        LineSettingsService.SaveSettings(settings, plainToken)
        _loadedProtectedTokenBase64 = LineSettingsService.ProtectToken(plainToken)
        Return settings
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
            Dim settings As LineSettings = SaveCurrentSettings()
            If Not settings.AutoSendEnabled Then
                MessageBox.Show("กรุณาติ๊ก 'เปิดใช้งานการส่งรายงานอัตโนมัติ' ก่อนติดตั้งงาน Windows",
                                "ยังไม่ได้เปิดใช้งาน",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
                Return
            End If

            Dim result = TaskSchedulerService.SyncScheduleTasks(settings.AutoSendRules)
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
        Dim result = TaskSchedulerService.RemoveAllTasks()
        RefreshTaskStatusLabel()

        MessageBox.Show(result.Message,
                        If(result.Success, "ยกเลิกสำเร็จ", "แจ้งเตือน"),
                        MessageBoxButtons.OK,
                        If(result.Success, MessageBoxIcon.Information, MessageBoxIcon.Warning))
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim settings As LineSettings = SaveCurrentSettings()

            Dim extraMessage As String = String.Empty
            If TaskSchedulerService.IsTaskRegistered() Then
                If settings.AutoSendEnabled AndAlso settings.AutoSendRules.Count > 0 Then
                    Dim syncResult = TaskSchedulerService.SyncScheduleTasks(settings.AutoSendRules)
                    extraMessage = Environment.NewLine & syncResult.Message
                Else
                    Dim removeResult = TaskSchedulerService.RemoveAllTasks()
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
