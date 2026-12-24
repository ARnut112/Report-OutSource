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
        menuMain = New MenuStrip()
        mnuFile = New ToolStripMenuItem()
        mnuExportExcel = New ToolStripMenuItem()
        mnuSendLine = New ToolStripMenuItem()
        mnuFileSeparator = New ToolStripSeparator()
        mnuExit = New ToolStripMenuItem()
        mnuReports = New ToolStripMenuItem()
        mnuAllReports = New ToolStripMenuItem()
        mnuSettings = New ToolStripMenuItem()
        mnuDatabaseSettings = New ToolStripMenuItem()
        mnuLineSettings = New ToolStripMenuItem()
        mnuMasterData = New ToolStripMenuItem()
        mnuManageDepartmentsMachines = New ToolStripMenuItem()
        mnuHelp = New ToolStripMenuItem()
        mnuUsageGuide = New ToolStripMenuItem()
        mnuAbout = New ToolStripMenuItem()
        lblTitle = New Label()
        lblDate = New Label()
        dtpReportDate = New DateTimePicker()
        lblTime = New Label()
        dtpReportTime = New DateTimePicker()
        lblDepartment = New Label()
        cmbDepartment = New ComboBox()
        cmbMachine = New ComboBox()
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
        btnSendLine = New Button()
        Label1 = New Label()
        lblCurrentDateTime = New Label()
        btnEdit = New Button()
        Label3 = New Label()
        cmbStatus = New ComboBox()
        menuMain.SuspendLayout()
        CType(nudDurationMinutes, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvReports, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' menuMain
        ' 
        menuMain.Items.AddRange(New ToolStripItem() {mnuFile, mnuReports, mnuSettings, mnuMasterData, mnuHelp})
        menuMain.Location = New Point(0, 0)
        menuMain.Name = "menuMain"
        menuMain.Size = New Size(850, 24)
        menuMain.TabIndex = 0
        menuMain.Text = "เมนูหลัก"
        ' 
        ' mnuFile
        ' 
        mnuFile.DropDownItems.AddRange(New ToolStripItem() {mnuExportExcel, mnuSendLine, mnuFileSeparator, mnuExit})
        mnuFile.Name = "mnuFile"
        mnuFile.Size = New Size(38, 20)
        mnuFile.Text = "ไฟล์"
        ' 
        ' mnuExportExcel
        ' 
        mnuExportExcel.Name = "mnuExportExcel"
        mnuExportExcel.Size = New Size(198, 22)
        mnuExportExcel.Text = "ส่งออกรายงาน Excel (.xlsx)"
        ' 
        ' mnuSendLine
        ' 
        mnuSendLine.Name = "mnuSendLine"
        mnuSendLine.Size = New Size(198, 22)
        mnuSendLine.Text = "ส่งสรุปรายงานเข้า LINE"
        ' 
        ' mnuFileSeparator
        ' 
        mnuFileSeparator.Name = "mnuFileSeparator"
        mnuFileSeparator.Size = New Size(195, 6)
        ' 
        ' mnuExit
        ' 
        mnuExit.Name = "mnuExit"
        mnuExit.Size = New Size(198, 22)
        mnuExit.Text = "ออกจากโปรแกรม"
        ' 
        ' mnuReports
        ' 
        mnuReports.DropDownItems.AddRange(New ToolStripItem() {mnuAllReports})
        mnuReports.Name = "mnuReports"
        mnuReports.Size = New Size(52, 20)
        mnuReports.Text = "รายงาน"
        ' 
        ' mnuAllReports
        ' 
        mnuAllReports.Name = "mnuAllReports"
        mnuAllReports.Size = New Size(233, 22)
        mnuAllReports.Text = "ดูรายงานทั้งหมด (สัปดาห์ / เดือน)..."
        ' 
        ' mnuSettings
        ' 
        mnuSettings.DropDownItems.AddRange(New ToolStripItem() {mnuDatabaseSettings, mnuLineSettings})
        mnuSettings.Name = "mnuSettings"
        mnuSettings.Size = New Size(43, 20)
        mnuSettings.Text = "ตั้งค่า"
        ' 
        ' mnuDatabaseSettings
        ' 
        mnuDatabaseSettings.Name = "mnuDatabaseSettings"
        mnuDatabaseSettings.Size = New Size(204, 22)
        mnuDatabaseSettings.Text = "ตั้งค่าการเชื่อมต่อฐานข้อมูล..."
        ' 
        ' mnuLineSettings
        ' 
        mnuLineSettings.Name = "mnuLineSettings"
        mnuLineSettings.Size = New Size(204, 22)
        mnuLineSettings.Text = "ตั้งค่าการส่งไฟล์/รายงาน"
        ' 
        ' mnuMasterData
        ' 
        mnuMasterData.DropDownItems.AddRange(New ToolStripItem() {mnuManageDepartmentsMachines})
        mnuMasterData.Name = "mnuMasterData"
        mnuMasterData.Size = New Size(65, 20)
        mnuMasterData.Text = "ข้อมูลหลัก"
        ' 
        ' mnuManageDepartmentsMachines
        ' 
        mnuManageDepartmentsMachines.Name = "mnuManageDepartmentsMachines"
        mnuManageDepartmentsMachines.Size = New Size(177, 22)
        mnuManageDepartmentsMachines.Text = "จัดการแผนก / เครื่อง..."
        ' 
        ' mnuHelp
        ' 
        mnuHelp.DropDownItems.AddRange(New ToolStripItem() {mnuUsageGuide, mnuAbout})
        mnuHelp.Name = "mnuHelp"
        mnuHelp.Size = New Size(59, 20)
        mnuHelp.Text = "ช่วยเหลือ"
        ' 
        ' mnuUsageGuide
        ' 
        mnuUsageGuide.Name = "mnuUsageGuide"
        mnuUsageGuide.Size = New Size(189, 22)
        mnuUsageGuide.Text = "วิธีตั้งค่าและใช้งานเบื้องต้น"
        ' 
        ' mnuAbout
        ' 
        mnuAbout.Name = "mnuAbout"
        mnuAbout.Size = New Size(189, 22)
        mnuAbout.Text = "เกี่ยวกับโปรแกรม"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 22F, FontStyle.Bold)
        lblTitle.Location = New Point(21, 33)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(305, 41)
        lblTitle.TabIndex = 1
        lblTitle.Text = "บันทึกรายงานแจ้งซ่อม"
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.Location = New Point(26, 118)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(26, 15)
        lblDate.TabIndex = 4
        lblDate.Text = "วันที่"
        ' 
        ' dtpReportDate
        ' 
        dtpReportDate.Format = DateTimePickerFormat.Short
        dtpReportDate.Location = New Point(27, 134)
        dtpReportDate.Name = "dtpReportDate"
        dtpReportDate.Size = New Size(109, 23)
        dtpReportDate.TabIndex = 5
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.Location = New Point(162, 117)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(26, 15)
        lblTime.TabIndex = 6
        lblTime.Text = "เวลา"
        ' 
        ' dtpReportTime
        ' 
        dtpReportTime.Format = DateTimePickerFormat.Time
        dtpReportTime.Location = New Point(162, 135)
        dtpReportTime.Name = "dtpReportTime"
        dtpReportTime.ShowUpDown = True
        dtpReportTime.Size = New Size(113, 23)
        dtpReportTime.TabIndex = 7
        ' 
        ' lblDepartment
        ' 
        lblDepartment.AutoSize = True
        lblDepartment.Location = New Point(425, 116)
        lblDepartment.Name = "lblDepartment"
        lblDepartment.Size = New Size(34, 15)
        lblDepartment.TabIndex = 10
        lblDepartment.Text = "แผนก"
        ' 
        ' cmbDepartment
        ' 
        cmbDepartment.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbDepartment.AutoCompleteSource = AutoCompleteSource.ListItems
        cmbDepartment.FormattingEnabled = True
        cmbDepartment.Location = New Point(425, 134)
        cmbDepartment.Name = "cmbDepartment"
        cmbDepartment.Size = New Size(137, 23)
        cmbDepartment.TabIndex = 11
        ' 
        ' cmbMachine
        ' 
        cmbMachine.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbMachine.AutoCompleteSource = AutoCompleteSource.ListItems
        cmbMachine.FormattingEnabled = True
        cmbMachine.Location = New Point(568, 134)
        cmbMachine.Name = "cmbMachine"
        cmbMachine.Size = New Size(137, 23)
        cmbMachine.TabIndex = 13
        ' 
        ' lblMachine
        ' 
        lblMachine.AutoSize = True
        lblMachine.Location = New Point(568, 116)
        lblMachine.Name = "lblMachine"
        lblMachine.Size = New Size(33, 15)
        lblMachine.TabIndex = 12
        lblMachine.Text = "เครื่อง"
        ' 
        ' txtSymptom
        ' 
        txtSymptom.Location = New Point(20, 186)
        txtSymptom.Multiline = True
        txtSymptom.Name = "txtSymptom"
        txtSymptom.PlaceholderText = "กรอกอาการที่ได้รับแจ้ง"
        txtSymptom.Size = New Size(389, 116)
        txtSymptom.TabIndex = 17
        ' 
        ' lblSymptom
        ' 
        lblSymptom.AutoSize = True
        lblSymptom.Location = New Point(20, 168)
        lblSymptom.Name = "lblSymptom"
        lblSymptom.Size = New Size(35, 15)
        lblSymptom.TabIndex = 16
        lblSymptom.Text = "อาการ"
        ' 
        ' lblDuration
        ' 
        lblDuration.AutoSize = True
        lblDuration.Location = New Point(711, 116)
        lblDuration.Name = "lblDuration"
        lblDuration.Size = New Size(45, 15)
        lblDuration.TabIndex = 14
        lblDuration.Text = "เวลาที่ใช้"
        ' 
        ' nudDurationMinutes
        ' 
        nudDurationMinutes.Location = New Point(711, 135)
        nudDurationMinutes.Maximum = New Decimal(New Integer() {1440, 0, 0, 0})
        nudDurationMinutes.Name = "nudDurationMinutes"
        nudDurationMinutes.Size = New Size(116, 23)
        nudDurationMinutes.TabIndex = 15
        ' 
        ' txtResolution
        ' 
        txtResolution.Location = New Point(425, 186)
        txtResolution.Multiline = True
        txtResolution.Name = "txtResolution"
        txtResolution.PlaceholderText = "บอกวิธีแก้ไขคร่าวๆ "
        txtResolution.Size = New Size(402, 116)
        txtResolution.TabIndex = 19
        ' 
        ' lblResolution
        ' 
        lblResolution.AutoSize = True
        lblResolution.Location = New Point(427, 168)
        lblResolution.Name = "lblResolution"
        lblResolution.Size = New Size(43, 15)
        lblResolution.TabIndex = 18
        lblResolution.Text = "วิธีแก้ไข"
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.DarkCyan
        btnSave.ForeColor = Color.FloralWhite
        btnSave.Location = New Point(770, 308)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(57, 23)
        btnSave.TabIndex = 25
        btnSave.Text = "บันทึกรายการ"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(427, 308)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(57, 23)
        btnClear.TabIndex = 23
        btnClear.Text = "ล้างข้อมูล"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Crimson
        btnDelete.ForeColor = Color.LavenderBlush
        btnDelete.Location = New Point(334, 308)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(75, 23)
        btnDelete.TabIndex = 22
        btnDelete.Text = "ลบรายการ"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnLoad
        ' 
        btnLoad.Location = New Point(20, 308)
        btnLoad.Name = "btnLoad"
        btnLoad.Size = New Size(75, 23)
        btnLoad.TabIndex = 20
        btnLoad.Text = "แสดงรายการ"
        btnLoad.UseVisualStyleBackColor = True
        ' 
        ' dgvReports
        ' 
        dgvReports.AllowUserToAddRows = False
        dgvReports.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReports.Location = New Point(20, 337)
        dgvReports.MultiSelect = False
        dgvReports.Name = "dgvReports"
        dgvReports.ReadOnly = True
        dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReports.Size = New Size(807, 212)
        dgvReports.TabIndex = 26
        ' 
        ' btnExportCsv
        ' 
        btnExportCsv.Location = New Point(101, 308)
        btnExportCsv.Name = "btnExportCsv"
        btnExportCsv.Size = New Size(75, 23)
        btnExportCsv.TabIndex = 21
        btnExportCsv.Text = "ส่งออก CSV"
        btnExportCsv.UseVisualStyleBackColor = True
        ' 
        ' btnSendLine
        ' 
        btnSendLine.BackColor = Color.SeaGreen
        btnSendLine.ForeColor = Color.White
        btnSendLine.Location = New Point(182, 308)
        btnSendLine.Name = "btnSendLine"
        btnSendLine.Size = New Size(94, 23)
        btnSendLine.TabIndex = 27
        btnSendLine.Text = "ส่งเข้า LINE"
        btnSendLine.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(27, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(271, 15)
        Label1.TabIndex = 2
        Label1.Text = "หมายเหตุ : ก่อนกลับอย่าลืมปิดแอร์ ปิดไฟห้องน้ำ และตู้กดน้ำ"
        ' 
        ' lblCurrentDateTime
        ' 
        lblCurrentDateTime.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblCurrentDateTime.AutoSize = True
        lblCurrentDateTime.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblCurrentDateTime.Location = New Point(597, 39)
        lblCurrentDateTime.Name = "lblCurrentDateTime"
        lblCurrentDateTime.Size = New Size(128, 21)
        lblCurrentDateTime.TabIndex = 3
        lblCurrentDateTime.Text = "กำลังโหลดเวลา..."
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(707, 308)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(57, 23)
        btnEdit.TabIndex = 24
        btnEdit.Text = "แก้ไข"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(300, 117)
        Label3.Name = "Label3"
        Label3.Size = New Size(36, 15)
        Label3.TabIndex = 8
        Label3.Text = "สถานะ"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"รับแจ้ง", "ตรวจสอบ", "รอซ่อม", "กำลังซ่อม", "เสร็จสิ้น"})
        cmbStatus.Location = New Point(300, 135)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(109, 23)
        cmbStatus.TabIndex = 9
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(850, 561)
        Controls.Add(dgvReports)
        Controls.Add(btnSave)
        Controls.Add(btnEdit)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnSendLine)
        Controls.Add(btnExportCsv)
        Controls.Add(btnLoad)
        Controls.Add(txtResolution)
        Controls.Add(lblResolution)
        Controls.Add(txtSymptom)
        Controls.Add(lblSymptom)
        Controls.Add(nudDurationMinutes)
        Controls.Add(lblDuration)
        Controls.Add(cmbMachine)
        Controls.Add(lblMachine)
        Controls.Add(cmbDepartment)
        Controls.Add(lblDepartment)
        Controls.Add(cmbStatus)
        Controls.Add(Label3)
        Controls.Add(dtpReportTime)
        Controls.Add(lblTime)
        Controls.Add(dtpReportDate)
        Controls.Add(lblDate)
        Controls.Add(lblCurrentDateTime)
        Controls.Add(Label1)
        Controls.Add(lblTitle)
        Controls.Add(menuMain)
        MainMenuStrip = menuMain
        Name = "MainForm"
        Text = "ระบบบันทึกรายงานแจ้งซ่อมกะดึก"
        menuMain.ResumeLayout(False)
        menuMain.PerformLayout()
        CType(nudDurationMinutes, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvReports, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents menuMain As MenuStrip
    Friend WithEvents mnuFile As ToolStripMenuItem
    Friend WithEvents mnuExportExcel As ToolStripMenuItem
    Friend WithEvents mnuSendLine As ToolStripMenuItem
    Friend WithEvents mnuFileSeparator As ToolStripSeparator
    Friend WithEvents mnuExit As ToolStripMenuItem
    Friend WithEvents mnuReports As ToolStripMenuItem
    Friend WithEvents mnuAllReports As ToolStripMenuItem
    Friend WithEvents mnuSettings As ToolStripMenuItem
    Friend WithEvents mnuDatabaseSettings As ToolStripMenuItem
    Friend WithEvents mnuLineSettings As ToolStripMenuItem
    Friend WithEvents mnuMasterData As ToolStripMenuItem
    Friend WithEvents mnuManageDepartmentsMachines As ToolStripMenuItem
    Friend WithEvents mnuHelp As ToolStripMenuItem
    Friend WithEvents mnuUsageGuide As ToolStripMenuItem
    Friend WithEvents mnuAbout As ToolStripMenuItem
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents dtpReportDate As DateTimePicker
    Friend WithEvents lblTime As Label
    Friend WithEvents dtpReportTime As DateTimePicker
    Friend WithEvents lblDepartment As Label
    Friend WithEvents cmbDepartment As ComboBox
    Friend WithEvents cmbMachine As ComboBox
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
    Friend WithEvents btnSendLine As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCurrentDateTime As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbStatus As ComboBox

End Class
