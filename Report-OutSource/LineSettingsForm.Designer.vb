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
        lblAutoSendTime = New Label()
        dtpAutoSendTime = New DateTimePicker()
        lblAutoSendTarget = New Label()
        cmbAutoSendTarget = New ComboBox()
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
        grpLine.Size = New Size(588, 214)
        grpLine.TabIndex = 0
        grpLine.TabStop = False
        grpLine.Text = "การเชื่อมต่อ LINE Official Account (Messaging API)"
        '
        ' lblTargetId
        '
        lblTargetId.AutoSize = True
        lblTargetId.Location = New Point(18, 28)
        lblTargetId.Name = "lblTargetId"
        lblTargetId.Size = New Size(138, 15)
        lblTargetId.TabIndex = 0
        lblTargetId.Text = "Target ID (User / Group):"
        '
        ' txtTargetId
        '
        txtTargetId.Location = New Point(174, 25)
        txtTargetId.Name = "txtTargetId"
        txtTargetId.PlaceholderText = "ขึ้นต้นด้วย U... หรือ C..."
        txtTargetId.Size = New Size(392, 23)
        txtTargetId.TabIndex = 1
        '
        ' lblTargetHint
        '
        lblTargetHint.AutoSize = True
        lblTargetHint.ForeColor = Color.DimGray
        lblTargetHint.Location = New Point(174, 52)
        lblTargetHint.Name = "lblTargetHint"
        lblTargetHint.Size = New Size(315, 15)
        lblTargetHint.TabIndex = 2
        lblTargetHint.Text = "แชทส่วนตัว = U..., กลุ่ม LINE = C... (ต้องเชิญบอทเข้ากลุ่มก่อน)"
        '
        ' lblToken
        '
        lblToken.AutoSize = True
        lblToken.Location = New Point(18, 84)
        lblToken.Name = "lblToken"
        lblToken.Size = New Size(125, 15)
        lblToken.TabIndex = 3
        lblToken.Text = "Channel Access Token:"
        '
        ' txtChannelAccessToken
        '
        txtChannelAccessToken.Location = New Point(174, 81)
        txtChannelAccessToken.Name = "txtChannelAccessToken"
        txtChannelAccessToken.PlaceholderText = "วาง long-lived token ที่นี่"
        txtChannelAccessToken.Size = New Size(392, 23)
        txtChannelAccessToken.TabIndex = 4
        txtChannelAccessToken.UseSystemPasswordChar = True
        '
        ' lblTokenHint
        '
        lblTokenHint.AutoSize = True
        lblTokenHint.ForeColor = Color.DimGray
        lblTokenHint.Location = New Point(174, 108)
        lblTokenHint.Name = "lblTokenHint"
        lblTokenHint.Size = New Size(317, 15)
        lblTokenHint.TabIndex = 5
        lblTokenHint.Text = "Token จะถูกเข้ารหัสด้วย Windows DPAPI (ไม่เก็บเป็นข้อความธรรมดา)"
        '
        ' btnTestSend
        '
        btnTestSend.Location = New Point(18, 148)
        btnTestSend.Name = "btnTestSend"
        btnTestSend.Size = New Size(146, 30)
        btnTestSend.TabIndex = 6
        btnTestSend.Text = "ทดสอบส่งข้อความ"
        btnTestSend.UseVisualStyleBackColor = True
        '
        ' lblTestStatus
        '
        lblTestStatus.Location = New Point(174, 142)
        lblTestStatus.Name = "lblTestStatus"
        lblTestStatus.Size = New Size(392, 50)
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
        grpCloudExcel.Location = New Point(16, 236)
        grpCloudExcel.Name = "grpCloudExcel"
        grpCloudExcel.Size = New Size(588, 124)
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
        txtExcelExportFolder.Size = New Size(304, 23)
        txtExcelExportFolder.TabIndex = 1
        '
        ' btnBrowseFolder
        '
        btnBrowseFolder.Location = New Point(484, 24)
        btnBrowseFolder.Name = "btnBrowseFolder"
        btnBrowseFolder.Size = New Size(82, 25)
        btnBrowseFolder.TabIndex = 2
        btnBrowseFolder.Text = "เลือก..."
        btnBrowseFolder.UseVisualStyleBackColor = True
        '
        ' lblCloudUrl
        '
        lblCloudUrl.AutoSize = True
        lblCloudUrl.Location = New Point(18, 62)
        lblCloudUrl.Name = "lblCloudUrl"
        lblCloudUrl.Size = New Size(124, 15)
        lblCloudUrl.TabIndex = 3
        lblCloudUrl.Text = "ลิงก์แชร์โฟลเดอร์คลาวด์:"
        '
        ' txtCloudFolderUrl
        '
        txtCloudFolderUrl.Location = New Point(174, 59)
        txtCloudFolderUrl.Name = "txtCloudFolderUrl"
        txtCloudFolderUrl.PlaceholderText = "https://drive.google.com/drive/folders/..."
        txtCloudFolderUrl.Size = New Size(392, 23)
        txtCloudFolderUrl.TabIndex = 4
        '
        ' lblCloudHint
        '
        lblCloudHint.AutoSize = True
        lblCloudHint.ForeColor = Color.DimGray
        lblCloudHint.Location = New Point(18, 92)
        lblCloudHint.Name = "lblCloudHint"
        lblCloudHint.Size = New Size(478, 15)
        lblCloudHint.TabIndex = 5
        lblCloudHint.Text = "โปรแกรมจะบันทึกไฟล์ .xlsx ลงโฟลเดอร์นี้เพื่อให้ Google Drive / OneDrive ซิงค์ แล้วแนบลิงก์เข้า LINE"
        '
        ' grpAutoSend
        '
        grpAutoSend.Controls.Add(chkAutoSendEnabled)
        grpAutoSend.Controls.Add(lblAutoSendTime)
        grpAutoSend.Controls.Add(dtpAutoSendTime)
        grpAutoSend.Controls.Add(lblAutoSendTarget)
        grpAutoSend.Controls.Add(cmbAutoSendTarget)
        grpAutoSend.Controls.Add(lblAutoSendNote)
        grpAutoSend.Controls.Add(btnRegisterTask)
        grpAutoSend.Controls.Add(btnRemoveTask)
        grpAutoSend.Controls.Add(lblTaskStatus)
        grpAutoSend.Controls.Add(lblLastAutoSent)
        grpAutoSend.Location = New Point(16, 370)
        grpAutoSend.Name = "grpAutoSend"
        grpAutoSend.Size = New Size(588, 198)
        grpAutoSend.TabIndex = 2
        grpAutoSend.TabStop = False
        grpAutoSend.Text = "ตั้งเวลาส่งรายงานเข้า LINE อัตโนมัติ"
        '
        ' chkAutoSendEnabled
        '
        chkAutoSendEnabled.AutoSize = True
        chkAutoSendEnabled.Location = New Point(18, 26)
        chkAutoSendEnabled.Name = "chkAutoSendEnabled"
        chkAutoSendEnabled.Size = New Size(339, 19)
        chkAutoSendEnabled.TabIndex = 0
        chkAutoSendEnabled.Text = "เปิดใช้งานการส่งอัตโนมัติ (ขณะเปิดโปรแกรมค้างไว้)"
        chkAutoSendEnabled.UseVisualStyleBackColor = True
        '
        ' lblAutoSendTime
        '
        lblAutoSendTime.AutoSize = True
        lblAutoSendTime.Location = New Point(18, 60)
        lblAutoSendTime.Name = "lblAutoSendTime"
        lblAutoSendTime.Size = New Size(66, 15)
        lblAutoSendTime.TabIndex = 1
        lblAutoSendTime.Text = "เวลาที่ส่ง:"
        '
        ' dtpAutoSendTime
        '
        dtpAutoSendTime.CustomFormat = "HH:mm"
        dtpAutoSendTime.Format = DateTimePickerFormat.Custom
        dtpAutoSendTime.Location = New Point(96, 56)
        dtpAutoSendTime.Name = "dtpAutoSendTime"
        dtpAutoSendTime.ShowUpDown = True
        dtpAutoSendTime.Size = New Size(86, 23)
        dtpAutoSendTime.TabIndex = 2
        '
        ' lblAutoSendTarget
        '
        lblAutoSendTarget.AutoSize = True
        lblAutoSendTarget.Location = New Point(206, 60)
        lblAutoSendTarget.Name = "lblAutoSendTarget"
        lblAutoSendTarget.Size = New Size(82, 15)
        lblAutoSendTarget.TabIndex = 3
        lblAutoSendTarget.Text = "ข้อมูลที่ต้องการ:"
        '
        ' cmbAutoSendTarget
        '
        cmbAutoSendTarget.DropDownStyle = ComboBoxStyle.DropDownList
        cmbAutoSendTarget.FormattingEnabled = True
        cmbAutoSendTarget.Items.AddRange(New Object() {"รายงานของวันนี้", "รายงานของเมื่อวาน (เหมาะกับกะดึก)"})
        cmbAutoSendTarget.Location = New Point(296, 56)
        cmbAutoSendTarget.Name = "cmbAutoSendTarget"
        cmbAutoSendTarget.Size = New Size(270, 23)
        cmbAutoSendTarget.TabIndex = 4
        '
        ' lblAutoSendNote
        '
        lblAutoSendNote.ForeColor = Color.DimGray
        lblAutoSendNote.Location = New Point(18, 88)
        lblAutoSendNote.Name = "lblAutoSendNote"
        lblAutoSendNote.Size = New Size(548, 28)
        lblAutoSendNote.TabIndex = 5
        lblAutoSendNote.Text = "หมายเหตุ: หากไม่มีงานแจ้งซ่อมในวันนั้น โปรแกรมจะส่งข้อความแจ้งว่า ""ไม่มีรายงานแจ้งซ่อม"" ให้อัตโนมัติ"
        '
        ' btnRegisterTask
        '
        btnRegisterTask.Location = New Point(18, 122)
        btnRegisterTask.Name = "btnRegisterTask"
        btnRegisterTask.Size = New Size(204, 28)
        btnRegisterTask.TabIndex = 6
        btnRegisterTask.Text = "ตั้งค่าให้ส่งอัตโนมัติแม้ปิดโปรแกรม"
        btnRegisterTask.UseVisualStyleBackColor = True
        '
        ' btnRemoveTask
        '
        btnRemoveTask.Location = New Point(230, 122)
        btnRemoveTask.Name = "btnRemoveTask"
        btnRemoveTask.Size = New Size(134, 28)
        btnRemoveTask.TabIndex = 7
        btnRemoveTask.Text = "ยกเลิกงาน Windows"
        btnRemoveTask.UseVisualStyleBackColor = True
        '
        ' lblTaskStatus
        '
        lblTaskStatus.AutoSize = True
        lblTaskStatus.ForeColor = Color.DimGray
        lblTaskStatus.Location = New Point(372, 128)
        lblTaskStatus.Name = "lblTaskStatus"
        lblTaskStatus.Size = New Size(146, 15)
        lblTaskStatus.TabIndex = 8
        lblTaskStatus.Text = "Task Scheduler: ยังไม่ได้ตั้ง"
        '
        ' lblLastAutoSent
        '
        lblLastAutoSent.AutoSize = True
        lblLastAutoSent.ForeColor = Color.DarkSlateGray
        lblLastAutoSent.Location = New Point(18, 164)
        lblLastAutoSent.Name = "lblLastAutoSent"
        lblLastAutoSent.Size = New Size(165, 15)
        lblLastAutoSent.TabIndex = 9
        lblLastAutoSent.Text = "ส่งอัตโนมัติล่าสุด: ยังไม่เคยส่ง"
        '
        ' lblSettingsPath
        '
        lblSettingsPath.AutoEllipsis = True
        lblSettingsPath.ForeColor = Color.DimGray
        lblSettingsPath.Location = New Point(16, 582)
        lblSettingsPath.Name = "lblSettingsPath"
        lblSettingsPath.Size = New Size(348, 30)
        lblSettingsPath.TabIndex = 3
        lblSettingsPath.Text = "ไฟล์ตั้งค่า:"
        lblSettingsPath.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnSave
        '
        btnSave.BackColor = Color.SeaGreen
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(372, 582)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(130, 30)
        btnSave.TabIndex = 4
        btnSave.Text = "บันทึกการตั้งค่า"
        btnSave.UseVisualStyleBackColor = False
        '
        ' btnCancel
        '
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(510, 582)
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
        ClientSize = New Size(620, 626)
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
    Friend WithEvents lblAutoSendTime As Label
    Friend WithEvents dtpAutoSendTime As DateTimePicker
    Friend WithEvents lblAutoSendTarget As Label
    Friend WithEvents cmbAutoSendTarget As ComboBox
    Friend WithEvents lblAutoSendNote As Label
    Friend WithEvents btnRegisterTask As Button
    Friend WithEvents btnRemoveTask As Button
    Friend WithEvents lblTaskStatus As Label
    Friend WithEvents lblLastAutoSent As Label
    Friend WithEvents lblSettingsPath As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
