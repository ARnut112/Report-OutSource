<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DatabaseSettingsForm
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
        lblProvider = New Label()
        cmbProvider = New ComboBox()
        grpConnection = New GroupBox()
        lblServer = New Label()
        txtServer = New TextBox()
        lblDatabase = New Label()
        txtDatabase = New TextBox()
        lblAuth = New Label()
        rbWindowsAuth = New RadioButton()
        rbSqlAuth = New RadioButton()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        lblPasswordHint = New Label()
        grpSupabase = New GroupBox()
        lblSupabaseUrl = New Label()
        txtSupabaseUrl = New TextBox()
        lblSupabaseKey = New Label()
        txtSupabaseApiKey = New TextBox()
        lblSupabaseHint = New Label()
        btnTestConnection = New Button()
        lblTestStatus = New Label()
        grpScript = New GroupBox()
        btnGenerateScript = New Button()
        btnCopyScript = New Button()
        txtSqlScript = New TextBox()
        lblSettingsPath = New Label()
        btnSave = New Button()
        btnCancel = New Button()
        grpConnection.SuspendLayout()
        grpSupabase.SuspendLayout()
        grpScript.SuspendLayout()
        SuspendLayout()
        '
        ' lblProvider
        '
        lblProvider.AutoSize = True
        lblProvider.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblProvider.Location = New Point(16, 17)
        lblProvider.Name = "lblProvider"
        lblProvider.Size = New Size(84, 17)
        lblProvider.TabIndex = 0
        lblProvider.Text = "ชนิดฐานข้อมูล:"
        '
        ' cmbProvider
        '
        cmbProvider.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProvider.Font = New Font("Segoe UI", 9.5F)
        cmbProvider.FormattingEnabled = True
        cmbProvider.Items.AddRange(New Object() {"SQL Server (ในเครื่อง / LAN)", "Supabase (ออนไลน์ / Cloud)"})
        cmbProvider.Location = New Point(112, 13)
        cmbProvider.Name = "cmbProvider"
        cmbProvider.Size = New Size(260, 25)
        cmbProvider.TabIndex = 1
        '
        ' grpConnection
        '
        grpConnection.Controls.Add(lblServer)
        grpConnection.Controls.Add(txtServer)
        grpConnection.Controls.Add(lblDatabase)
        grpConnection.Controls.Add(txtDatabase)
        grpConnection.Controls.Add(lblAuth)
        grpConnection.Controls.Add(rbWindowsAuth)
        grpConnection.Controls.Add(rbSqlAuth)
        grpConnection.Controls.Add(lblUsername)
        grpConnection.Controls.Add(txtUsername)
        grpConnection.Controls.Add(lblPassword)
        grpConnection.Controls.Add(txtPassword)
        grpConnection.Controls.Add(lblPasswordHint)
        grpConnection.Location = New Point(16, 48)
        grpConnection.Name = "grpConnection"
        grpConnection.Size = New Size(668, 192)
        grpConnection.TabIndex = 2
        grpConnection.TabStop = False
        grpConnection.Text = "การเชื่อมต่อ SQL Server"
        '
        ' lblServer
        '
        lblServer.AutoSize = True
        lblServer.Location = New Point(18, 28)
        lblServer.Name = "lblServer"
        lblServer.Size = New Size(125, 15)
        lblServer.TabIndex = 0
        lblServer.Text = "SQL Server / Instance:"
        '
        ' txtServer
        '
        txtServer.Location = New Point(176, 25)
        txtServer.Name = "txtServer"
        txtServer.PlaceholderText = "เช่น localhost\SQLEXPRESS02"
        txtServer.Size = New Size(470, 23)
        txtServer.TabIndex = 1
        '
        ' lblDatabase
        '
        lblDatabase.AutoSize = True
        lblDatabase.Location = New Point(18, 60)
        lblDatabase.Name = "lblDatabase"
        lblDatabase.Size = New Size(76, 15)
        lblDatabase.TabIndex = 2
        lblDatabase.Text = "ชื่อฐานข้อมูล:"
        '
        ' txtDatabase
        '
        txtDatabase.Location = New Point(176, 57)
        txtDatabase.Name = "txtDatabase"
        txtDatabase.PlaceholderText = "เช่น NightShiftRepairReport"
        txtDatabase.Size = New Size(470, 23)
        txtDatabase.TabIndex = 3
        '
        ' lblAuth
        '
        lblAuth.AutoSize = True
        lblAuth.Location = New Point(18, 94)
        lblAuth.Name = "lblAuth"
        lblAuth.Size = New Size(116, 15)
        lblAuth.TabIndex = 4
        lblAuth.Text = "รูปแบบการยืนยันตัวตน:"
        '
        ' rbWindowsAuth
        '
        rbWindowsAuth.AutoSize = True
        rbWindowsAuth.Checked = True
        rbWindowsAuth.Location = New Point(176, 92)
        rbWindowsAuth.Name = "rbWindowsAuth"
        rbWindowsAuth.Size = New Size(156, 19)
        rbWindowsAuth.TabIndex = 5
        rbWindowsAuth.TabStop = True
        rbWindowsAuth.Text = "Windows Authentication"
        rbWindowsAuth.UseVisualStyleBackColor = True
        '
        ' rbSqlAuth
        '
        rbSqlAuth.AutoSize = True
        rbSqlAuth.Location = New Point(352, 92)
        rbSqlAuth.Name = "rbSqlAuth"
        rbSqlAuth.Size = New Size(173, 19)
        rbSqlAuth.TabIndex = 6
        rbSqlAuth.Text = "SQL Server Authentication"
        rbSqlAuth.UseVisualStyleBackColor = True
        '
        ' lblUsername
        '
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(18, 128)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(63, 15)
        lblUsername.TabIndex = 7
        lblUsername.Text = "Username:"
        '
        ' txtUsername
        '
        txtUsername.Enabled = False
        txtUsername.Location = New Point(176, 125)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(220, 23)
        txtUsername.TabIndex = 8
        '
        ' lblPassword
        '
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(18, 160)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(60, 15)
        lblPassword.TabIndex = 9
        lblPassword.Text = "Password:"
        '
        ' txtPassword
        '
        txtPassword.Enabled = False
        txtPassword.Location = New Point(176, 157)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(220, 23)
        txtPassword.TabIndex = 10
        txtPassword.UseSystemPasswordChar = True
        '
        ' lblPasswordHint
        '
        lblPasswordHint.AutoSize = True
        lblPasswordHint.ForeColor = Color.DimGray
        lblPasswordHint.Location = New Point(404, 160)
        lblPasswordHint.Name = "lblPasswordHint"
        lblPasswordHint.Size = New Size(230, 15)
        lblPasswordHint.TabIndex = 11
        lblPasswordHint.Text = "รหัสผ่านจะถูกเข้ารหัสด้วย Windows DPAPI"
        '
        ' grpSupabase
        '
        grpSupabase.Controls.Add(lblSupabaseUrl)
        grpSupabase.Controls.Add(txtSupabaseUrl)
        grpSupabase.Controls.Add(lblSupabaseKey)
        grpSupabase.Controls.Add(txtSupabaseApiKey)
        grpSupabase.Controls.Add(lblSupabaseHint)
        grpSupabase.Location = New Point(16, 48)
        grpSupabase.Name = "grpSupabase"
        grpSupabase.Size = New Size(668, 192)
        grpSupabase.TabIndex = 3
        grpSupabase.TabStop = False
        grpSupabase.Text = "การเชื่อมต่อ Supabase (REST API / PostgreSQL ออนไลน์)"
        grpSupabase.Visible = False
        '
        ' lblSupabaseUrl
        '
        lblSupabaseUrl.AutoSize = True
        lblSupabaseUrl.Location = New Point(18, 36)
        lblSupabaseUrl.Name = "lblSupabaseUrl"
        lblSupabaseUrl.Size = New Size(75, 15)
        lblSupabaseUrl.TabIndex = 0
        lblSupabaseUrl.Text = "Project URL:"
        '
        ' txtSupabaseUrl
        '
        txtSupabaseUrl.Location = New Point(176, 33)
        txtSupabaseUrl.Name = "txtSupabaseUrl"
        txtSupabaseUrl.PlaceholderText = "https://xxxxxxxx.supabase.co"
        txtSupabaseUrl.Size = New Size(470, 23)
        txtSupabaseUrl.TabIndex = 1
        '
        ' lblSupabaseKey
        '
        lblSupabaseKey.AutoSize = True
        lblSupabaseKey.Location = New Point(18, 76)
        lblSupabaseKey.Name = "lblSupabaseKey"
        lblSupabaseKey.Size = New Size(134, 15)
        lblSupabaseKey.TabIndex = 2
        lblSupabaseKey.Text = "API Key (anon / public):"
        '
        ' txtSupabaseApiKey
        '
        txtSupabaseApiKey.Location = New Point(176, 73)
        txtSupabaseApiKey.Name = "txtSupabaseApiKey"
        txtSupabaseApiKey.PlaceholderText = "วาง publishable / anon key (ห้ามใช้ service_role)"
        txtSupabaseApiKey.Size = New Size(470, 23)
        txtSupabaseApiKey.TabIndex = 3
        txtSupabaseApiKey.UseSystemPasswordChar = True
        '
        ' lblSupabaseHint
        '
        lblSupabaseHint.ForeColor = Color.DimGray
        lblSupabaseHint.Location = New Point(18, 118)
        lblSupabaseHint.Name = "lblSupabaseHint"
        lblSupabaseHint.Size = New Size(628, 52)
        lblSupabaseHint.TabIndex = 4
        lblSupabaseHint.Text = "วิธีหาค่า: เปิดโปรเจกต์บน supabase.com → Project Settings → API → คัดลอก Project URL และ Publishable / anon key (API Key จะถูกเข้ารหัสด้วย Windows DPAPI)"
        '
        ' btnTestConnection
        '
        btnTestConnection.Location = New Point(16, 250)
        btnTestConnection.Name = "btnTestConnection"
        btnTestConnection.Size = New Size(146, 30)
        btnTestConnection.TabIndex = 4
        btnTestConnection.Text = "ทดสอบการเชื่อมต่อ"
        btnTestConnection.UseVisualStyleBackColor = True
        '
        ' lblTestStatus
        '
        lblTestStatus.Location = New Point(172, 248)
        lblTestStatus.Name = "lblTestStatus"
        lblTestStatus.Size = New Size(512, 34)
        lblTestStatus.TabIndex = 5
        lblTestStatus.Text = "ยังไม่ได้ทดสอบการเชื่อมต่อ"
        lblTestStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' grpScript
        '
        grpScript.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        grpScript.Controls.Add(btnGenerateScript)
        grpScript.Controls.Add(btnCopyScript)
        grpScript.Controls.Add(txtSqlScript)
        grpScript.Location = New Point(16, 290)
        grpScript.Name = "grpScript"
        grpScript.Size = New Size(668, 232)
        grpScript.TabIndex = 6
        grpScript.TabStop = False
        grpScript.Text = "สคริปต์สร้างฐานข้อมูลและตารางทั้งหมด"
        '
        ' btnGenerateScript
        '
        btnGenerateScript.Location = New Point(18, 24)
        btnGenerateScript.Name = "btnGenerateScript"
        btnGenerateScript.Size = New Size(120, 28)
        btnGenerateScript.TabIndex = 0
        btnGenerateScript.Text = "สร้างสคริปต์"
        btnGenerateScript.UseVisualStyleBackColor = True
        '
        ' btnCopyScript
        '
        btnCopyScript.Location = New Point(146, 24)
        btnCopyScript.Name = "btnCopyScript"
        btnCopyScript.Size = New Size(120, 28)
        btnCopyScript.TabIndex = 1
        btnCopyScript.Text = "คัดลอก SQL"
        btnCopyScript.UseVisualStyleBackColor = True
        '
        ' txtSqlScript
        '
        txtSqlScript.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtSqlScript.Font = New Font("Consolas", 9.5F)
        txtSqlScript.Location = New Point(18, 60)
        txtSqlScript.Multiline = True
        txtSqlScript.Name = "txtSqlScript"
        txtSqlScript.ReadOnly = True
        txtSqlScript.ScrollBars = ScrollBars.Both
        txtSqlScript.Size = New Size(632, 158)
        txtSqlScript.TabIndex = 2
        txtSqlScript.WordWrap = False
        '
        ' lblSettingsPath
        '
        lblSettingsPath.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblSettingsPath.AutoEllipsis = True
        lblSettingsPath.ForeColor = Color.DimGray
        lblSettingsPath.Location = New Point(16, 536)
        lblSettingsPath.Name = "lblSettingsPath"
        lblSettingsPath.Size = New Size(424, 30)
        lblSettingsPath.TabIndex = 7
        lblSettingsPath.Text = "ตำแหน่งไฟล์ตั้งค่า:"
        lblSettingsPath.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnSave
        '
        btnSave.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnSave.BackColor = Color.DarkCyan
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(448, 536)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(132, 30)
        btnSave.TabIndex = 8
        btnSave.Text = "บันทึกการตั้งค่า"
        btnSave.UseVisualStyleBackColor = False
        '
        ' btnCancel
        '
        btnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(590, 536)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 30)
        btnCancel.TabIndex = 9
        btnCancel.Text = "ยกเลิก"
        btnCancel.UseVisualStyleBackColor = True
        '
        ' DatabaseSettingsForm
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnCancel
        ClientSize = New Size(700, 578)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(lblSettingsPath)
        Controls.Add(grpScript)
        Controls.Add(lblTestStatus)
        Controls.Add(btnTestConnection)
        Controls.Add(grpSupabase)
        Controls.Add(grpConnection)
        Controls.Add(cmbProvider)
        Controls.Add(lblProvider)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "DatabaseSettingsForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "ตั้งค่าฐานข้อมูล"
        grpConnection.ResumeLayout(False)
        grpConnection.PerformLayout()
        grpSupabase.ResumeLayout(False)
        grpSupabase.PerformLayout()
        grpScript.ResumeLayout(False)
        grpScript.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblProvider As Label
    Friend WithEvents cmbProvider As ComboBox
    Friend WithEvents grpConnection As GroupBox
    Friend WithEvents lblServer As Label
    Friend WithEvents txtServer As TextBox
    Friend WithEvents lblDatabase As Label
    Friend WithEvents txtDatabase As TextBox
    Friend WithEvents lblAuth As Label
    Friend WithEvents rbWindowsAuth As RadioButton
    Friend WithEvents rbSqlAuth As RadioButton
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblPasswordHint As Label
    Friend WithEvents grpSupabase As GroupBox
    Friend WithEvents lblSupabaseUrl As Label
    Friend WithEvents txtSupabaseUrl As TextBox
    Friend WithEvents lblSupabaseKey As Label
    Friend WithEvents txtSupabaseApiKey As TextBox
    Friend WithEvents lblSupabaseHint As Label
    Friend WithEvents btnTestConnection As Button
    Friend WithEvents lblTestStatus As Label
    Friend WithEvents grpScript As GroupBox
    Friend WithEvents btnGenerateScript As Button
    Friend WithEvents btnCopyScript As Button
    Friend WithEvents txtSqlScript As TextBox
    Friend WithEvents lblSettingsPath As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
