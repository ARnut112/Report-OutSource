<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LineSettingsForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        grpLine = New GroupBox()
        lblTargetId = New Label()
        txtTargetId = New TextBox()
        lblTargetHint = New Label()
        lblToken = New Label()
        txtChannelAccessToken = New TextBox()
        lblTokenHint = New Label()
        btnTestSend = New Button()
        lblTestStatus = New Label()
        grpCloudExcel = New GroupBox()
        lblExcelFolder = New Label()
        txtExcelExportFolder = New TextBox()
        btnBrowseFolder = New Button()
        lblCloudUrl = New Label()
        txtCloudFolderUrl = New TextBox()
        lblCloudHint = New Label()
        grpAutoSend = New GroupBox()
        chkAutoSendEnabled = New CheckBox()
        lblDays = New Label()
        chkMon = New CheckBox()
        chkTue = New CheckBox()
        chkWed = New CheckBox()
        chkThu = New CheckBox()
        chkFri = New CheckBox()
        chkSat = New CheckBox()
        chkSun = New CheckBox()
        lblAutoSendTime = New Label()
        dtpAutoSendTime = New DateTimePicker()
        lblAutoSendTarget = New Label()
        cmbAutoSendTarget = New ComboBox()
        btnAddRule = New Button()
        lstAutoSendRules = New ListBox()
        btnRemoveRule = New Button()
        lblAutoSendNote = New Label()
        btnRegisterTask = New Button()
        btnRemoveTask = New Button()
        lblTaskStatus = New Label()
        lblLastAutoSent = New Label()
        lblSettingsPath = New Label()
        btnSave = New Button()
        btnCancel = New Button()
        grpLine.SuspendLayout()
        grpCloudExcel.SuspendLayout()
        grpAutoSend.SuspendLayout()
        SuspendLayout()
        '
        ' grpLine
        '
        grpLine.Controls.Add(lblTargetId)
        grpLine.Controls.Add(txtTargetId)
        grpLine.Controls.Add(lblTargetHint)
        grpLine.Controls.Add(lblToken)
        grpLine.Controls.Add(txtChannelAccessToken)
        grpLine.Controls.Add(lblTokenHint)
        grpLine.Controls.Add(btnTestSend)
        grpLine.Controls.Add(lblTestStatus)
        grpLine.Location = New Point(16, 12)
        grpLine.Name = "grpLine"
        grpLine.Size = New Size(612, 200)
        grpLine.TabIndex = 0
        grpLine.TabStop = False
        grpLine.Text = "การเชื่อมต่อ LINE Official Account (Messaging API)"
        '
        ' lblTargetId
        '
        lblTargetId.AutoSize = True
        lblTargetId.Location = New Point(18, 26)
        lblTargetId.Name = "lblTargetId"
        lblTargetId.Size = New Size(138, 15)
        lblTargetId.TabIndex = 0
        lblTargetId.Text = "Target ID (User / Group):"
        '
        ' txtTargetId
        '
        txtTargetId.Location = New Point(174, 23)
        txtTargetId.Name = "txtTargetId"
        txtTargetId.PlaceholderText = "ขึ้นต้นด้วย U... หรือ C..."
        txtTargetId.Size = New Size(416, 23)
        txtTargetId.TabIndex = 1
        '
        ' lblTargetHint
        '
        lblTargetHint.AutoSize = True
        lblTargetHint.ForeColor = Color.DimGray
        lblTargetHint.Location = New Point(174, 50)
        lblTargetHint.Name = "lblTargetHint"
        lblTargetHint.Size = New Size(315, 15)
        lblTargetHint.TabIndex = 2
        lblTargetHint.Text = "แชทส่วนตัว = U..., กลุ่ม LINE = C... (ต้องเชิญบอทเข้ากลุ่มก่อน)"
        '
        ' lblToken
        '
        lblToken.AutoSize = True
        lblToken.Location = New Point(18, 80)
        lblToken.Name = "lblToken"
        lblToken.Size = New Size(125, 15)
        lblToken.TabIndex = 3
        lblToken.Text = "Channel Access Token:"
        '
        ' txtChannelAccessToken
        '
        txtChannelAccessToken.Location = New Point(174, 77)
        txtChannelAccessToken.Name = "txtChannelAccessToken"
        txtChannelAccessToken.PlaceholderText = "วาง long-lived token ที่นี่"
        txtChannelAccessToken.Size = New Size(416, 23)
        txtChannelAccessToken.TabIndex = 4
        txtChannelAccessToken.UseSystemPasswordChar = True
        '
        ' lblTokenHint
        '
        lblTokenHint.AutoSize = True
        lblTokenHint.ForeColor = Color.DimGray
        lblTokenHint.Location = New Point(174, 104)
        lblTokenHint.Name = "lblTokenHint"
        lblTokenHint.Size = New Size(317, 15)
        lblTokenHint.TabIndex = 5
        lblTokenHint.Text = "Token จะถูกเข้ารหัสด้วย Windows DPAPI (ไม่เก็บเป็นข้อความธรรมดา)"
        '
        ' btnTestSend
        '
        btnTestSend.Location = New Point(18, 140)
        btnTestSend.Name = "btnTestSend"
        btnTestSend.Size = New Size(146, 30)
        btnTestSend.TabIndex = 6
        btnTestSend.Text = "ทดสอบส่งข้อความ"
        btnTestSend.UseVisualStyleBackColor = True
        '
        ' lblTestStatus
        '
        lblTestStatus.Location = New Point(174, 134)
        lblTestStatus.Name = "lblTestStatus"
        lblTestStatus.Size = New Size(416, 48)
        lblTestStatus.TabIndex = 7
        lblTestStatus.Text = "ยังไม่ได้ทดสอบการส่งข้อความ"
        lblTestStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' grpCloudExcel
        '
        grpCloudExcel.Controls.Add(lblExcelFolder)
        grpCloudExcel.Controls.Add(txtExcelExportFolder)
        grpCloudExcel.Controls.Add(btnBrowseFolder)
        grpCloudExcel.Controls.Add(lblCloudUrl)
        grpCloudExcel.Controls.Add(txtCloudFolderUrl)
        grpCloudExcel.Controls.Add(lblCloudHint)
        grpCloudExcel.Location = New Point(16, 220)
        grpCloudExcel.Name = "grpCloudExcel"
        grpCloudExcel.Size = New Size(612, 118)
        grpCloudExcel.TabIndex = 1
        grpCloudExcel.TabStop = False
        grpCloudExcel.Text = "แนบไฟล์ Excel ผ่าน Google Drive / OneDrive (ทางเลือก)"
        '
        ' lblExcelFolder
        '
        lblExcelFolder.AutoSize = True
        lblExcelFolder.Location = New Point(18, 28)
        lblExcelFolder.Name = "lblExcelFolder"
        lblExcelFolder.Size = New Size(140, 15)
        lblExcelFolder.TabIndex = 0
        lblExcelFolder.Text = "โฟลเดอร์ที่ซิงค์บนเครื่อง:"
        '
        ' txtExcelExportFolder
        '
        txtExcelExportFolder.Location = New Point(174, 25)
        txtExcelExportFolder.Name = "txtExcelExportFolder"
        txtExcelExportFolder.PlaceholderText = "เช่น G:\My Drive\RepairReports หรือ C:\Users\...\OneDrive\Reports"
        txtExcelExportFolder.Size = New Size(328, 23)
        txtExcelExportFolder.TabIndex = 1
        '
        ' btnBrowseFolder
        '
        btnBrowseFolder.Location = New Point(508, 24)
        btnBrowseFolder.Name = "btnBrowseFolder"
        btnBrowseFolder.Size = New Size(82, 25)
        btnBrowseFolder.TabIndex = 2
        btnBrowseFolder.Text = "เลือก..."
        btnBrowseFolder.UseVisualStyleBackColor = True
        '
        ' lblCloudUrl
        '
        lblCloudUrl.AutoSize = True
        lblCloudUrl.Location = New Point(18, 60)
        lblCloudUrl.Name = "lblCloudUrl"
        lblCloudUrl.Size = New Size(124, 15)
        lblCloudUrl.TabIndex = 3
        lblCloudUrl.Text = "ลิงก์แชร์โฟลเดอร์คลาวด์:"
        '
        ' txtCloudFolderUrl
        '
        txtCloudFolderUrl.Location = New Point(174, 57)
        txtCloudFolderUrl.Name = "txtCloudFolderUrl"
        txtCloudFolderUrl.PlaceholderText = "https://drive.google.com/drive/folders/..."
        txtCloudFolderUrl.Size = New Size(416, 23)
        txtCloudFolderUrl.TabIndex = 4
        '
        ' lblCloudHint
        '
        lblCloudHint.AutoSize = True
        lblCloudHint.ForeColor = Color.DimGray
        lblCloudHint.Location = New Point(18, 88)
        lblCloudHint.Name = "lblCloudHint"
        lblCloudHint.Size = New Size(478, 15)
        lblCloudHint.TabIndex = 5
        lblCloudHint.Text = "โปรแกรมจะบันทึกไฟล์ .xlsx ลงโฟลเดอร์นี้เพื่อให้ Google Drive / OneDrive ซิงค์ แล้วแนบลิงก์เข้า LINE"
        '
        ' grpAutoSend
        '
        grpAutoSend.Controls.Add(chkAutoSendEnabled)
        grpAutoSend.Controls.Add(lblDays)
        grpAutoSend.Controls.Add(chkMon)
        grpAutoSend.Controls.Add(chkTue)
        grpAutoSend.Controls.Add(chkWed)
        grpAutoSend.Controls.Add(chkThu)
        grpAutoSend.Controls.Add(chkFri)
        grpAutoSend.Controls.Add(chkSat)
        grpAutoSend.Controls.Add(chkSun)
        grpAutoSend.Controls.Add(lblAutoSendTime)
        grpAutoSend.Controls.Add(dtpAutoSendTime)
        grpAutoSend.Controls.Add(lblAutoSendTarget)
        grpAutoSend.Controls.Add(cmbAutoSendTarget)
        grpAutoSend.Controls.Add(btnAddRule)
        grpAutoSend.Controls.Add(lstAutoSendRules)
        grpAutoSend.Controls.Add(btnRemoveRule)
        grpAutoSend.Controls.Add(lblAutoSendNote)
        grpAutoSend.Controls.Add(btnRegisterTask)
        grpAutoSend.Controls.Add(btnRemoveTask)
        grpAutoSend.Controls.Add(lblTaskStatus)
        grpAutoSend.Controls.Add(lblLastAutoSent)
        grpAutoSend.Location = New Point(16, 346)
        grpAutoSend.Name = "grpAutoSend"
        grpAutoSend.Size = New Size(612, 304)
        grpAutoSend.TabIndex = 2
        grpAutoSend.TabStop = False
        grpAutoSend.Text = "ตั้งเวลาส่งรายงานเข้า LINE อัตโนมัติ (รองรับตารางเข้ากะสลับวัน/เวลา)"
        '
        ' chkAutoSendEnabled
        '
        chkAutoSendEnabled.AutoSize = True
        chkAutoSendEnabled.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        chkAutoSendEnabled.Location = New Point(18, 24)
        chkAutoSendEnabled.Name = "chkAutoSendEnabled"
        chkAutoSendEnabled.Size = New Size(204, 19)
        chkAutoSendEnabled.TabIndex = 0
        chkAutoSendEnabled.Text = "เปิดใช้งานการส่งรายงานอัตโนมัติ"
        chkAutoSendEnabled.UseVisualStyleBackColor = True
        '
        ' lblDays
        '
        lblDays.AutoSize = True
        lblDays.Location = New Point(18, 54)
        lblDays.Name = "lblDays"
        lblDays.Size = New Size(56, 15)
        lblDays.TabIndex = 1
        lblDays.Text = "เลือกวัน:"
        '
        ' chkMon
        '
        chkMon.AutoSize = True
        chkMon.Location = New Point(82, 52)
        chkMon.Name = "chkMon"
        chkMon.Size = New Size(38, 19)
        chkMon.TabIndex = 2
        chkMon.Text = "จ."
        chkMon.UseVisualStyleBackColor = True
        '
        ' chkTue
        '
        chkTue.AutoSize = True
        chkTue.Location = New Point(128, 52)
        chkTue.Name = "chkTue"
        chkTue.Size = New Size(39, 19)
        chkTue.TabIndex = 3
        chkTue.Text = "อ."
        chkTue.UseVisualStyleBackColor = True
        '
        ' chkWed
        '
        chkWed.AutoSize = True
        chkWed.Location = New Point(174, 52)
        chkWed.Name = "chkWed"
        chkWed.Size = New Size(41, 19)
        chkWed.TabIndex = 4
        chkWed.Text = "พ."
        chkWed.UseVisualStyleBackColor = True
        '
        ' chkThu
        '
        chkThu.AutoSize = True
        chkThu.Location = New Point(222, 52)
        chkThu.Name = "chkThu"
        chkThu.Size = New Size(46, 19)
        chkThu.TabIndex = 5
        chkThu.Text = "พฤ."
        chkThu.UseVisualStyleBackColor = True
        '
        ' chkFri
        '
        chkFri.AutoSize = True
        chkFri.Location = New Point(276, 52)
        chkFri.Name = "chkFri"
        chkFri.Size = New Size(40, 19)
        chkFri.TabIndex = 6
        chkFri.Text = "ศ."
        chkFri.UseVisualStyleBackColor = True
        '
        ' chkSat
        '
        chkSat.AutoSize = True
        chkSat.Location = New Point(324, 52)
        chkSat.Name = "chkSat"
        chkSat.Size = New Size(40, 19)
        chkSat.TabIndex = 7
        chkSat.Text = "ส."
        chkSat.UseVisualStyleBackColor = True
        '
        ' chkSun
        '
        chkSun.AutoSize = True
        chkSun.Location = New Point(372, 52)
        chkSun.Name = "chkSun"
        chkSun.Size = New Size(46, 19)
        chkSun.TabIndex = 8
        chkSun.Text = "อา."
        chkSun.UseVisualStyleBackColor = True
        '
        ' lblAutoSendTime
        '
        lblAutoSendTime.AutoSize = True
        lblAutoSendTime.Location = New Point(18, 86)
        lblAutoSendTime.Name = "lblAutoSendTime"
        lblAutoSendTime.Size = New Size(66, 15)
        lblAutoSendTime.TabIndex = 9
        lblAutoSendTime.Text = "เวลาที่ส่ง:"
        '
        ' dtpAutoSendTime
        '
        dtpAutoSendTime.CustomFormat = "HH:mm"
        dtpAutoSendTime.Format = DateTimePickerFormat.Custom
        dtpAutoSendTime.Location = New Point(82, 82)
        dtpAutoSendTime.Name = "dtpAutoSendTime"
        dtpAutoSendTime.ShowUpDown = True
        dtpAutoSendTime.Size = New Size(82, 23)
        dtpAutoSendTime.TabIndex = 10
        '
        ' lblAutoSendTarget
        '
        lblAutoSendTarget.AutoSize = True
        lblAutoSendTarget.Location = New Point(176, 86)
        lblAutoSendTarget.Name = "lblAutoSendTarget"
        lblAutoSendTarget.Size = New Size(42, 15)
        lblAutoSendTarget.TabIndex = 11
        lblAutoSendTarget.Text = "ข้อมูล:"
        '
        ' cmbAutoSendTarget
        '
        cmbAutoSendTarget.DropDownStyle = ComboBoxStyle.DropDownList
        cmbAutoSendTarget.FormattingEnabled = True
        cmbAutoSendTarget.Items.AddRange(New Object() {"รายงานของวันนี้", "รายงานของเมื่อวาน (เหมาะกับกะดึก)"})
        cmbAutoSendTarget.Location = New Point(222, 82)
        cmbAutoSendTarget.Name = "cmbAutoSendTarget"
        cmbAutoSendTarget.Size = New Size(244, 23)
        cmbAutoSendTarget.TabIndex = 12
        '
        ' btnAddRule
        '
        btnAddRule.BackColor = Color.DarkCyan
        btnAddRule.ForeColor = Color.White
        btnAddRule.Location = New Point(474, 80)
        btnAddRule.Name = "btnAddRule"
        btnAddRule.Size = New Size(116, 27)
        btnAddRule.TabIndex = 13
        btnAddRule.Text = "+ เพิ่มช่วงเวลา"
        btnAddRule.UseVisualStyleBackColor = False
        '
        ' lstAutoSendRules
        '
        lstAutoSendRules.FormattingEnabled = True
        lstAutoSendRules.ItemHeight = 15
        lstAutoSendRules.Location = New Point(18, 114)
        lstAutoSendRules.Name = "lstAutoSendRules"
        lstAutoSendRules.Size = New Size(448, 84)
        lstAutoSendRules.TabIndex = 14
        '
        ' btnRemoveRule
        '
        btnRemoveRule.BackColor = Color.Crimson
        btnRemoveRule.ForeColor = Color.White
        btnRemoveRule.Location = New Point(474, 114)
        btnRemoveRule.Name = "btnRemoveRule"
        btnRemoveRule.Size = New Size(116, 30)
        btnRemoveRule.TabIndex = 15
        btnRemoveRule.Text = "ลบช่วงที่เลือก"
        btnRemoveRule.UseVisualStyleBackColor = False
        '
        ' lblAutoSendNote
        '
        lblAutoSendNote.ForeColor = Color.DimGray
        lblAutoSendNote.Location = New Point(18, 206)
        lblAutoSendNote.Name = "lblAutoSendNote"
        lblAutoSendNote.Size = New Size(572, 20)
        lblAutoSendNote.TabIndex = 16
        lblAutoSendNote.Text = "ตัวอย่าง: จ.-พฤ. เวลา 16:30 น. (วันนี้) • ศ. หยุด (ไม่เลือก) • ส.-อา. เวลา 07:00 น. (เมื่อวาน)"
        '
        ' btnRegisterTask
        '
        btnRegisterTask.Location = New Point(18, 232)
        btnRegisterTask.Name = "btnRegisterTask"
        btnRegisterTask.Size = New Size(216, 28)
        btnRegisterTask.TabIndex = 17
        btnRegisterTask.Text = "ตั้งค่าให้ส่งอัตโนมัติแม้ปิดโปรแกรม"
        btnRegisterTask.UseVisualStyleBackColor = True
        '
        ' btnRemoveTask
        '
        btnRemoveTask.Location = New Point(242, 232)
        btnRemoveTask.Name = "btnRemoveTask"
        btnRemoveTask.Size = New Size(134, 28)
        btnRemoveTask.TabIndex = 18
        btnRemoveTask.Text = "ยกเลิกงาน Windows"
        btnRemoveTask.UseVisualStyleBackColor = True
        '
        ' lblTaskStatus
        '
        lblTaskStatus.AutoSize = True
        lblTaskStatus.ForeColor = Color.DimGray
        lblTaskStatus.Location = New Point(386, 238)
        lblTaskStatus.Name = "lblTaskStatus"
        lblTaskStatus.Size = New Size(146, 15)
        lblTaskStatus.TabIndex = 19
        lblTaskStatus.Text = "Task Scheduler: ยังไม่ได้ตั้ง"
        '
        ' lblLastAutoSent
        '
        lblLastAutoSent.AutoSize = True
        lblLastAutoSent.ForeColor = Color.DarkSlateGray
        lblLastAutoSent.Location = New Point(18, 272)
        lblLastAutoSent.Name = "lblLastAutoSent"
        lblLastAutoSent.Size = New Size(165, 15)
        lblLastAutoSent.TabIndex = 20
        lblLastAutoSent.Text = "ส่งอัตโนมัติล่าสุด: ยังไม่เคยส่ง"
        '
        ' lblSettingsPath
        '
        lblSettingsPath.AutoEllipsis = True
        lblSettingsPath.ForeColor = Color.DimGray
        lblSettingsPath.Location = New Point(16, 660)
        lblSettingsPath.Name = "lblSettingsPath"
        lblSettingsPath.Size = New Size(372, 30)
        lblSettingsPath.TabIndex = 3
        lblSettingsPath.Text = "ไฟล์ตั้งค่า:"
        lblSettingsPath.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnSave
        '
        btnSave.BackColor = Color.SeaGreen
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(396, 660)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(130, 30)
        btnSave.TabIndex = 4
        btnSave.Text = "บันทึกการตั้งค่า"
        btnSave.UseVisualStyleBackColor = False
        '
        ' btnCancel
        '
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(534, 660)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 30)
        btnCancel.TabIndex = 5
        btnCancel.Text = "ยกเลิก"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' LineSettingsForm
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnCancel
        ClientSize = New Size(644, 704)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(lblSettingsPath)
        Controls.Add(grpAutoSend)
        Controls.Add(grpCloudExcel)
        Controls.Add(grpLine)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "LineSettingsForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "ตั้งค่า LINE OA"
        grpLine.ResumeLayout(False)
        grpLine.PerformLayout()
        grpCloudExcel.ResumeLayout(False)
        grpCloudExcel.PerformLayout()
        grpAutoSend.ResumeLayout(False)
        grpAutoSend.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpLine As GroupBox
    Friend WithEvents lblTargetId As Label
    Friend WithEvents txtTargetId As TextBox
    Friend WithEvents lblTargetHint As Label
    Friend WithEvents lblToken As Label
    Friend WithEvents txtChannelAccessToken As TextBox
    Friend WithEvents lblTokenHint As Label
    Friend WithEvents btnTestSend As Button
    Friend WithEvents lblTestStatus As Label
    Friend WithEvents grpCloudExcel As GroupBox
    Friend WithEvents lblExcelFolder As Label
    Friend WithEvents txtExcelExportFolder As TextBox
    Friend WithEvents btnBrowseFolder As Button
    Friend WithEvents lblCloudUrl As Label
    Friend WithEvents txtCloudFolderUrl As TextBox
    Friend WithEvents lblCloudHint As Label
    Friend WithEvents grpAutoSend As GroupBox
    Friend WithEvents chkAutoSendEnabled As CheckBox
    Friend WithEvents lblDays As Label
    Friend WithEvents chkMon As CheckBox
    Friend WithEvents chkTue As CheckBox
    Friend WithEvents chkWed As CheckBox
    Friend WithEvents chkThu As CheckBox
    Friend WithEvents chkFri As CheckBox
    Friend WithEvents chkSat As CheckBox
    Friend WithEvents chkSun As CheckBox
    Friend WithEvents lblAutoSendTime As Label
    Friend WithEvents dtpAutoSendTime As DateTimePicker
    Friend WithEvents lblAutoSendTarget As Label
    Friend WithEvents cmbAutoSendTarget As ComboBox
    Friend WithEvents btnAddRule As Button
    Friend WithEvents lstAutoSendRules As ListBox
    Friend WithEvents btnRemoveRule As Button
    Friend WithEvents lblAutoSendNote As Label
    Friend WithEvents btnRegisterTask As Button
    Friend WithEvents btnRemoveTask As Button
    Friend WithEvents lblTaskStatus As Label
    Friend WithEvents lblLastAutoSent As Label
    Friend WithEvents lblSettingsPath As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
