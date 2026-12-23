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
        lblSettingsPath = New Label()
        btnSave = New Button()
        btnCancel = New Button()
        grpLine.SuspendLayout()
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
        grpLine.Size = New Size(588, 224)
        grpLine.TabIndex = 0
        grpLine.TabStop = False
        grpLine.Text = "การเชื่อมต่อ LINE Official Account (Messaging API)"
        '
        ' lblTargetId
        '
        lblTargetId.AutoSize = True
        lblTargetId.Location = New Point(18, 30)
        lblTargetId.Name = "lblTargetId"
        lblTargetId.Size = New Size(138, 15)
        lblTargetId.TabIndex = 0
        lblTargetId.Text = "Target ID (User / Group):"
        '
        ' txtTargetId
        '
        txtTargetId.Location = New Point(174, 27)
        txtTargetId.Name = "txtTargetId"
        txtTargetId.PlaceholderText = "ขึ้นต้นด้วย U... หรือ C..."
        txtTargetId.Size = New Size(392, 23)
        txtTargetId.TabIndex = 1
        '
        ' lblTargetHint
        '
        lblTargetHint.AutoSize = True
        lblTargetHint.ForeColor = Color.DimGray
        lblTargetHint.Location = New Point(174, 54)
        lblTargetHint.Name = "lblTargetHint"
        lblTargetHint.Size = New Size(315, 15)
        lblTargetHint.TabIndex = 2
        lblTargetHint.Text = "แชทส่วนตัว = U..., กลุ่ม LINE = C... (ต้องเชิญบอทเข้ากลุ่มก่อน)"
        '
        ' lblToken
        '
        lblToken.AutoSize = True
        lblToken.Location = New Point(18, 88)
        lblToken.Name = "lblToken"
        lblToken.Size = New Size(125, 15)
        lblToken.TabIndex = 3
        lblToken.Text = "Channel Access Token:"
        '
        ' txtChannelAccessToken
        '
        txtChannelAccessToken.Location = New Point(174, 85)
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
        lblTokenHint.Location = New Point(174, 112)
        lblTokenHint.Name = "lblTokenHint"
        lblTokenHint.Size = New Size(317, 15)
        lblTokenHint.TabIndex = 5
        lblTokenHint.Text = "Token จะถูกเข้ารหัสด้วย Windows DPAPI (ไม่เก็บเป็นข้อความธรรมดา)"
        '
        ' btnTestSend
        '
        btnTestSend.Location = New Point(18, 154)
        btnTestSend.Name = "btnTestSend"
        btnTestSend.Size = New Size(146, 30)
        btnTestSend.TabIndex = 6
        btnTestSend.Text = "ทดสอบส่งข้อความ"
        btnTestSend.UseVisualStyleBackColor = True
        '
        ' lblTestStatus
        '
        lblTestStatus.Location = New Point(174, 150)
        lblTestStatus.Name = "lblTestStatus"
        lblTestStatus.Size = New Size(392, 54)
        lblTestStatus.TabIndex = 7
        lblTestStatus.Text = "ยังไม่ได้ทดสอบการส่งข้อความ"
        lblTestStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblSettingsPath
        '
        lblSettingsPath.AutoEllipsis = True
        lblSettingsPath.ForeColor = Color.DimGray
        lblSettingsPath.Location = New Point(16, 250)
        lblSettingsPath.Name = "lblSettingsPath"
        lblSettingsPath.Size = New Size(348, 30)
        lblSettingsPath.TabIndex = 1
        lblSettingsPath.Text = "ไฟล์ตั้งค่า:"
        lblSettingsPath.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnSave
        '
        btnSave.BackColor = Color.SeaGreen
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(372, 250)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(130, 30)
        btnSave.TabIndex = 2
        btnSave.Text = "บันทึกการตั้งค่า"
        btnSave.UseVisualStyleBackColor = False
        '
        ' btnCancel
        '
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(510, 250)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 30)
        btnCancel.TabIndex = 3
        btnCancel.Text = "ยกเลิก"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' LineSettingsForm
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnCancel
        ClientSize = New Size(620, 294)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(lblSettingsPath)
        Controls.Add(grpLine)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "LineSettingsForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "ตั้งค่า LINE OA"
        grpLine.ResumeLayout(False)
        grpLine.PerformLayout()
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
    Friend WithEvents lblSettingsPath As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
