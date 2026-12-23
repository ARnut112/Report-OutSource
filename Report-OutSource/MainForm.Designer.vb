<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblDate = New Label()
        dtpReportDate = New DateTimePicker()
        lblTime = New Label()
        dtpReportTime = New DateTimePicker()
        lblDepartment = New Label()
        txtDepartment = New TextBox()
        txtMachine = New TextBox()
        lblMachine = New Label()
        txtSymptom = New TextBox()
        lblSymptom = New Label()
        lblDuration = New Label()
        nudDurationMinutes = New NumericUpDown()
        txtResolution = New TextBox()
        lblResolution = New Label()
        btnSave = New Button()
        btnClear = New Button()
        btnDelete = New Button()
        btnLoad = New Button()
        dgvReports = New DataGridView()
        btnExportCsv = New Button()
        Label1 = New Label()
        lblCurrentDateTime = New Label()
        btnEdit = New Button()
        btnDatabaseSettings = New Button()
        Label2 = New Label()
        Label3 = New Label()
        cmbStatus = New ComboBox()
        CType(nudDurationMinutes, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvReports, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold)
        lblTitle.Location = New Point(21, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(305, 41)
        lblTitle.TabIndex = 0
        lblTitle.Text = "บันทึกรายงานแจ้งซ่อม"
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.Location = New Point(26, 94)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(26, 15)
        lblDate.TabIndex = 1
        lblDate.Text = "วันที่"
        ' 
        ' dtpReportDate
        ' 
        dtpReportDate.Format = DateTimePickerFormat.Short
        dtpReportDate.Location = New Point(27, 110)
        dtpReportDate.Name = "dtpReportDate"
        dtpReportDate.Size = New Size(109, 23)
        dtpReportDate.TabIndex = 2
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.Location = New Point(162, 93)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(26, 15)
        lblTime.TabIndex = 3
        lblTime.Text = "เวลา"
        ' 
        ' dtpReportTime
        ' 
        dtpReportTime.Format = DateTimePickerFormat.Time
        dtpReportTime.Location = New Point(162, 111)
        dtpReportTime.Name = "dtpReportTime"
        dtpReportTime.ShowUpDown = True
        dtpReportTime.Size = New Size(113, 23)
        dtpReportTime.TabIndex = 4
        ' 
        ' lblDepartment
        ' 
        lblDepartment.AutoSize = True
        lblDepartment.Location = New Point(425, 92)
        lblDepartment.Name = "lblDepartment"
        lblDepartment.Size = New Size(34, 15)
        lblDepartment.TabIndex = 5
        lblDepartment.Text = "แผนก"
        ' 
        ' txtDepartment
        ' 
        txtDepartment.Location = New Point(425, 110)
        txtDepartment.Name = "txtDepartment"
        txtDepartment.PlaceholderText = "เช่น ห้องชั่ง"
        txtDepartment.Size = New Size(137, 23)
        txtDepartment.TabIndex = 6
        ' 
        ' txtMachine
        ' 
        txtMachine.Location = New Point(568, 110)
        txtMachine.Name = "txtMachine"
        txtMachine.PlaceholderText = "เช่น ชั่ง B "
        txtMachine.Size = New Size(137, 23)
        txtMachine.TabIndex = 8
        ' 
        ' lblMachine
        ' 
        lblMachine.AutoSize = True
        lblMachine.Location = New Point(568, 92)
        lblMachine.Name = "lblMachine"
        lblMachine.Size = New Size(33, 15)
        lblMachine.TabIndex = 7
        lblMachine.Text = "เครื่อง"
        ' 
        ' txtSymptom
        ' 
        txtSymptom.Location = New Point(20, 162)
        txtSymptom.Multiline = True
        txtSymptom.Name = "txtSymptom"
        txtSymptom.PlaceholderText = "กรอกอาการที่ได้รับแจ้ง"
        txtSymptom.Size = New Size(389, 116)
        txtSymptom.TabIndex = 10
        ' 
        ' lblSymptom
        ' 
        lblSymptom.AutoSize = True
        lblSymptom.Location = New Point(20, 144)
        lblSymptom.Name = "lblSymptom"
        lblSymptom.Size = New Size(35, 15)
        lblSymptom.TabIndex = 9
        lblSymptom.Text = "อาการ"
        ' 
        ' lblDuration
        ' 
        lblDuration.AutoSize = True
        lblDuration.Location = New Point(711, 92)
        lblDuration.Name = "lblDuration"
        lblDuration.Size = New Size(45, 15)
        lblDuration.TabIndex = 11
        lblDuration.Text = "เวลาที่ใช้"
        ' 
        ' nudDurationMinutes
        ' 
        nudDurationMinutes.Location = New Point(711, 111)
        nudDurationMinutes.Maximum = New Decimal(New Integer() {1440, 0, 0, 0})
        nudDurationMinutes.Name = "nudDurationMinutes"
        nudDurationMinutes.Size = New Size(116, 23)
        nudDurationMinutes.TabIndex = 12
        ' 
        ' txtResolution
        ' 
        txtResolution.Location = New Point(425, 162)
        txtResolution.Multiline = True
        txtResolution.Name = "txtResolution"
        txtResolution.PlaceholderText = "บอกวิธีแก้ไขคร่าวๆ "
        txtResolution.Size = New Size(402, 116)
        txtResolution.TabIndex = 14
        ' 
        ' lblResolution
        ' 
        lblResolution.AutoSize = True
        lblResolution.Location = New Point(427, 144)
        lblResolution.Name = "lblResolution"
        lblResolution.Size = New Size(43, 15)
        lblResolution.TabIndex = 13
        lblResolution.Text = "วิธีแก้ไข"
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.DarkCyan
        btnSave.ForeColor = Color.FloralWhite
        btnSave.Location = New Point(770, 284)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(57, 23)
        btnSave.TabIndex = 15
        btnSave.Text = "บันทึกรายการ"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(707, 284)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(57, 23)
        btnClear.TabIndex = 16
        btnClear.Text = "ล้างข้อมูล"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Crimson
        btnDelete.ForeColor = Color.LavenderBlush
        btnDelete.Location = New Point(334, 284)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(75, 23)
        btnDelete.TabIndex = 17
        btnDelete.Text = "ลบรายการ"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnLoad
        ' 
        btnLoad.Location = New Point(20, 284)
        btnLoad.Name = "btnLoad"
        btnLoad.Size = New Size(75, 23)
        btnLoad.TabIndex = 18
        btnLoad.Text = "แสดงรายการ"
        btnLoad.UseVisualStyleBackColor = True
        ' 
        ' dgvReports
        ' 
        dgvReports.AllowUserToAddRows = False
        dgvReports.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReports.Location = New Point(20, 313)
        dgvReports.MultiSelect = False
        dgvReports.Name = "dgvReports"
        dgvReports.ReadOnly = True
        dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReports.Size = New Size(807, 212)
        dgvReports.TabIndex = 19
        ' 
        ' btnExportCsv
        ' 
        btnExportCsv.Location = New Point(101, 284)
        btnExportCsv.Name = "btnExportCsv"
        btnExportCsv.Size = New Size(75, 23)
        btnExportCsv.TabIndex = 20
        btnExportCsv.Text = "ส่งออก CSV"
        btnExportCsv.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(27, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(271, 15)
        Label1.TabIndex = 21
        Label1.Text = "หมายเหตุ : ก่อนกลับอย่าลืมปิดแอร์ ปิดไฟห้องน้ำ และตู้กดน้ำ"
        ' 
        ' lblCurrentDateTime
        ' 
        lblCurrentDateTime.AutoSize = True
        lblCurrentDateTime.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblCurrentDateTime.Location = New Point(597, 15)
        lblCurrentDateTime.Name = "lblCurrentDateTime"
        lblCurrentDateTime.Size = New Size(128, 21)
        lblCurrentDateTime.TabIndex = 22
        lblCurrentDateTime.Text = "กำลังโหลดเวลา..."
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(425, 284)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(57, 23)
        btnEdit.TabIndex = 23
        btnEdit.Text = "แก้ไข"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnDatabaseSettings
        ' 
        btnDatabaseSettings.BackColor = SystemColors.ButtonHighlight
        btnDatabaseSettings.Font = New Font("Segoe UI", 9.0F)
        btnDatabaseSettings.ForeColor = Color.Black
        btnDatabaseSettings.Location = New Point(800, 38)
        btnDatabaseSettings.Name = "btnDatabaseSettings"
        btnDatabaseSettings.Size = New Size(26, 23)
        btnDatabaseSettings.TabIndex = 24
        btnDatabaseSettings.Text = "⚙"
        btnDatabaseSettings.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(668, 42)
        Label2.Name = "Label2"
        Label2.Size = New Size(132, 15)
        Label2.TabIndex = 25
        Label2.Text = "เชื่อมต่อฐานข้อมูลใหม่ --->"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(300, 93)
        Label3.Name = "Label3"
        Label3.Size = New Size(36, 15)
        Label3.TabIndex = 26
        Label3.Text = "สถานะ"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"รับแจ้ง", "ตรวจสอบ", "รอซ่อม", "กำลังซ่อม", "เสร็จสิ้น"})
        cmbStatus.Location = New Point(300, 111)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(109, 23)
        cmbStatus.TabIndex = 27
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(850, 537)
        Controls.Add(cmbStatus)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnDatabaseSettings)
        Controls.Add(btnEdit)
        Controls.Add(lblCurrentDateTime)
        Controls.Add(Label1)
        Controls.Add(btnExportCsv)
        Controls.Add(dgvReports)
        Controls.Add(btnLoad)
        Controls.Add(btnDelete)
        Controls.Add(btnClear)
        Controls.Add(btnSave)
        Controls.Add(txtResolution)
        Controls.Add(lblResolution)
        Controls.Add(nudDurationMinutes)
        Controls.Add(lblDuration)
        Controls.Add(txtSymptom)
        Controls.Add(lblSymptom)
        Controls.Add(txtMachine)
        Controls.Add(lblMachine)
        Controls.Add(txtDepartment)
        Controls.Add(lblDepartment)
        Controls.Add(dtpReportTime)
        Controls.Add(lblTime)
        Controls.Add(dtpReportDate)
        Controls.Add(lblDate)
        Controls.Add(lblTitle)
        Name = "MainForm"
        Text = "ระบบบันทึกรายงานแจ้งซ่อมกะดึก"
        CType(nudDurationMinutes, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvReports, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents dtpReportDate As DateTimePicker
    Friend WithEvents lblTime As Label
    Friend WithEvents dtpReportTime As DateTimePicker
    Friend WithEvents lblDepartment As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents txtMachine As TextBox
    Friend WithEvents lblMachine As Label
    Friend WithEvents txtSymptom As TextBox
    Friend WithEvents lblSymptom As Label
    Friend WithEvents lblDuration As Label
    Friend WithEvents nudDurationMinutes As NumericUpDown
    Friend WithEvents txtResolution As TextBox
    Friend WithEvents lblResolution As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnLoad As Button
    Friend WithEvents dgvReports As DataGridView
    Friend WithEvents btnExportCsv As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCurrentDateTime As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDatabaseSettings As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbStatus As ComboBox

End Class
