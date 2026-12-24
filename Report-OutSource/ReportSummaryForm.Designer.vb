<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportSummaryForm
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
        grpFilter = New GroupBox()
        lblPeriod = New Label()
        cmbPeriod = New ComboBox()
        lblStartDate = New Label()
        dtpStartDate = New DateTimePicker()
        lblEndDate = New Label()
        dtpEndDate = New DateTimePicker()
        lblDepartmentFilter = New Label()
        cmbDepartmentFilter = New ComboBox()
        lblStatusFilter = New Label()
        cmbStatusFilter = New ComboBox()
        btnSearch = New Button()
        btnExportExcel = New Button()
        pnlSummary = New Panel()
        lblSummary = New Label()
        dgvSummary = New DataGridView()
        btnClose = New Button()
        grpFilter.SuspendLayout()
        pnlSummary.SuspendLayout()
        CType(dgvSummary, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' grpFilter
        '
        grpFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        grpFilter.Controls.Add(lblPeriod)
        grpFilter.Controls.Add(cmbPeriod)
        grpFilter.Controls.Add(lblStartDate)
        grpFilter.Controls.Add(dtpStartDate)
        grpFilter.Controls.Add(lblEndDate)
        grpFilter.Controls.Add(dtpEndDate)
        grpFilter.Controls.Add(lblDepartmentFilter)
        grpFilter.Controls.Add(cmbDepartmentFilter)
        grpFilter.Controls.Add(lblStatusFilter)
        grpFilter.Controls.Add(cmbStatusFilter)
        grpFilter.Controls.Add(btnSearch)
        grpFilter.Controls.Add(btnExportExcel)
        grpFilter.Location = New Point(16, 12)
        grpFilter.Name = "grpFilter"
        grpFilter.Size = New Size(988, 94)
        grpFilter.TabIndex = 0
        grpFilter.TabStop = False
        grpFilter.Text = "ตัวกรองรายงาน"
        '
        ' lblPeriod
        '
        lblPeriod.AutoSize = True
        lblPeriod.Location = New Point(16, 26)
        lblPeriod.Name = "lblPeriod"
        lblPeriod.Size = New Size(56, 15)
        lblPeriod.TabIndex = 0
        lblPeriod.Text = "ช่วงเวลา:"
        '
        ' cmbPeriod
        '
        cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriod.FormattingEnabled = True
        cmbPeriod.Items.AddRange(New Object() {"สัปดาห์นี้", "เดือนนี้", "กำหนดช่วงวันที่เอง", "ทั้งหมด"})
        cmbPeriod.Location = New Point(78, 22)
        cmbPeriod.Name = "cmbPeriod"
        cmbPeriod.Size = New Size(148, 23)
        cmbPeriod.TabIndex = 1
        '
        ' lblStartDate
        '
        lblStartDate.AutoSize = True
        lblStartDate.Location = New Point(242, 26)
        lblStartDate.Name = "lblStartDate"
        lblStartDate.Size = New Size(39, 15)
        lblStartDate.TabIndex = 2
        lblStartDate.Text = "ตั้งแต่:"
        '
        ' dtpStartDate
        '
        dtpStartDate.Format = DateTimePickerFormat.Short
        dtpStartDate.Location = New Point(288, 22)
        dtpStartDate.Name = "dtpStartDate"
        dtpStartDate.Size = New Size(130, 23)
        dtpStartDate.TabIndex = 3
        '
        ' lblEndDate
        '
        lblEndDate.AutoSize = True
        lblEndDate.Location = New Point(430, 26)
        lblEndDate.Name = "lblEndDate"
        lblEndDate.Size = New Size(24, 15)
        lblEndDate.TabIndex = 4
        lblEndDate.Text = "ถึง:"
        '
        ' dtpEndDate
        '
        dtpEndDate.Format = DateTimePickerFormat.Short
        dtpEndDate.Location = New Point(460, 22)
        dtpEndDate.Name = "dtpEndDate"
        dtpEndDate.Size = New Size(130, 23)
        dtpEndDate.TabIndex = 5
        '
        ' lblDepartmentFilter
        '
        lblDepartmentFilter.AutoSize = True
        lblDepartmentFilter.Location = New Point(16, 60)
        lblDepartmentFilter.Name = "lblDepartmentFilter"
        lblDepartmentFilter.Size = New Size(38, 15)
        lblDepartmentFilter.TabIndex = 6
        lblDepartmentFilter.Text = "แผนก:"
        '
        ' cmbDepartmentFilter
        '
        cmbDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDepartmentFilter.FormattingEnabled = True
        cmbDepartmentFilter.Location = New Point(78, 56)
        cmbDepartmentFilter.Name = "cmbDepartmentFilter"
        cmbDepartmentFilter.Size = New Size(180, 23)
        cmbDepartmentFilter.TabIndex = 7
        '
        ' lblStatusFilter
        '
        lblStatusFilter.AutoSize = True
        lblStatusFilter.Location = New Point(276, 60)
        lblStatusFilter.Name = "lblStatusFilter"
        lblStatusFilter.Size = New Size(40, 15)
        lblStatusFilter.TabIndex = 8
        lblStatusFilter.Text = "สถานะ:"
        '
        ' cmbStatusFilter
        '
        cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusFilter.FormattingEnabled = True
        cmbStatusFilter.Location = New Point(324, 56)
        cmbStatusFilter.Name = "cmbStatusFilter"
        cmbStatusFilter.Size = New Size(160, 23)
        cmbStatusFilter.TabIndex = 9
        '
        ' btnSearch
        '
        btnSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSearch.BackColor = Color.DarkCyan
        btnSearch.ForeColor = Color.White
        btnSearch.Location = New Point(688, 52)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(132, 30)
        btnSearch.TabIndex = 10
        btnSearch.Text = "แสดงรายงาน"
        btnSearch.UseVisualStyleBackColor = False
        '
        ' btnExportExcel
        '
        btnExportExcel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExportExcel.BackColor = Color.SeaGreen
        btnExportExcel.ForeColor = Color.White
        btnExportExcel.Location = New Point(828, 52)
        btnExportExcel.Name = "btnExportExcel"
        btnExportExcel.Size = New Size(144, 30)
        btnExportExcel.TabIndex = 11
        btnExportExcel.Text = "ส่งออก Excel (.xlsx)"
        btnExportExcel.UseVisualStyleBackColor = False
        '
        ' pnlSummary
        '
        pnlSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlSummary.BackColor = Color.FromArgb(241, 245, 249)
        pnlSummary.BorderStyle = BorderStyle.FixedSingle
        pnlSummary.Controls.Add(lblSummary)
        pnlSummary.Location = New Point(16, 114)
        pnlSummary.Name = "pnlSummary"
        pnlSummary.Size = New Size(988, 36)
        pnlSummary.TabIndex = 1
        '
        ' lblSummary
        '
        lblSummary.Dock = DockStyle.Fill
        lblSummary.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblSummary.ForeColor = Color.FromArgb(30, 41, 59)
        lblSummary.Location = New Point(0, 0)
        lblSummary.Name = "lblSummary"
        lblSummary.Padding = New Padding(10, 0, 10, 0)
        lblSummary.Size = New Size(986, 34)
        lblSummary.TabIndex = 0
        lblSummary.Text = "รวมทั้งหมด: 0 รายการ | เวลาซ่อมรวม: 0 นาที"
        lblSummary.TextAlign = ContentAlignment.MiddleLeft
        '
        ' dgvSummary
        '
        dgvSummary.AllowUserToAddRows = False
        dgvSummary.AllowUserToDeleteRows = False
        dgvSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        dgvSummary.BackgroundColor = Color.White
        dgvSummary.ColumnHeadersHeight = 32
        dgvSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvSummary.Location = New Point(16, 158)
        dgvSummary.MultiSelect = False
        dgvSummary.Name = "dgvSummary"
        dgvSummary.ReadOnly = True
        dgvSummary.RowHeadersVisible = False
        dgvSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSummary.Size = New Size(988, 426)
        dgvSummary.TabIndex = 2
        '
        ' btnClose
        '
        btnClose.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnClose.DialogResult = DialogResult.Cancel
        btnClose.Location = New Point(906, 594)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(98, 30)
        btnClose.TabIndex = 3
        btnClose.Text = "ปิด"
        btnClose.UseVisualStyleBackColor = True
        '
        ' ReportSummaryForm
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnClose
        ClientSize = New Size(1020, 636)
        Controls.Add(btnClose)
        Controls.Add(dgvSummary)
        Controls.Add(pnlSummary)
        Controls.Add(grpFilter)
        MinimumSize = New Size(860, 500)
        Name = "ReportSummaryForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "รายงานแจ้งซ่อมทั้งหมด (รายสัปดาห์ / รายเดือน / ช่วงวันที่)"
        grpFilter.ResumeLayout(False)
        grpFilter.PerformLayout()
        pnlSummary.ResumeLayout(False)
        CType(dgvSummary, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpFilter As GroupBox
    Friend WithEvents lblPeriod As Label
    Friend WithEvents cmbPeriod As ComboBox
    Friend WithEvents lblStartDate As Label
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents lblEndDate As Label
    Friend WithEvents dtpEndDate As DateTimePicker
    Friend WithEvents lblDepartmentFilter As Label
    Friend WithEvents cmbDepartmentFilter As ComboBox
    Friend WithEvents lblStatusFilter As Label
    Friend WithEvents cmbStatusFilter As ComboBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnExportExcel As Button
    Friend WithEvents pnlSummary As Panel
    Friend WithEvents lblSummary As Label
    Friend WithEvents dgvSummary As DataGridView
    Friend WithEvents btnClose As Button

End Class

