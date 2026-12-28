Imports System.ComponentModel

Public Class ReportSummaryForm

    Private Const AllOptionText As String = "ทั้งหมด"

    Private ReadOnly _reportRepository As IRepairReportRepository = RepositoryFactory.CreateRepairReportRepository()
    Private ReadOnly _masterDataRepository As IMasterDataRepository = RepositoryFactory.CreateMasterDataRepository()
    Private ReadOnly _csvExportService As New CsvExportService()

    Private _currentReports As New List(Of RepairReport)()
    Private _isInitializing As Boolean = True

    Private Sub ReportSummaryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureGridStyle()
        LoadFilterOptions()

        cmbPeriod.SelectedIndex = 1 ' เดือนนี้
        ApplyPeriodSelection()

        _isInitializing = False
        LoadSummaryReports()
    End Sub

    Private Sub ConfigureGridStyle()
        dgvSummary.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        dgvSummary.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvSummary.DefaultCellStyle.Padding = New Padding(4, 3, 4, 3)
        dgvSummary.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
    End Sub

    Private Sub LoadFilterOptions()
        cmbDepartmentFilter.Items.Clear()
        cmbDepartmentFilter.Items.Add(AllOptionText)
        Try
            For Each dept In _masterDataRepository.GetDepartments()
                cmbDepartmentFilter.Items.Add(dept)
            Next
        Catch ex As Exception
            ' หากยังไม่มีตาราง dbo.Departments ให้แสดงเฉพาะตัวเลือกทั้งหมด
        End Try
        cmbDepartmentFilter.SelectedIndex = 0

        cmbStatusFilter.Items.Clear()
        cmbStatusFilter.Items.Add(AllOptionText)
        For Each statusName In _masterDataRepository.GetStatuses()
            cmbStatusFilter.Items.Add(statusName)
        Next
        cmbStatusFilter.SelectedIndex = 0
    End Sub

    Private Sub ApplyPeriodSelection()
        Dim today As Date = Date.Today
        Select Case cmbPeriod.SelectedIndex
            Case 0 ' สัปดาห์นี้ (จันทร์ - อาทิตย์)
                Dim diff As Integer = (7 + (CInt(today.DayOfWeek) - CInt(DayOfWeek.Monday))) Mod 7
                Dim weekStart As Date = today.AddDays(-diff)
                dtpStartDate.Value = weekStart
                dtpEndDate.Value = weekStart.AddDays(6)
                dtpStartDate.Enabled = False
                dtpEndDate.Enabled = False
            Case 1 ' เดือนนี้
                Dim monthStart As New Date(today.Year, today.Month, 1)
                dtpStartDate.Value = monthStart
                dtpEndDate.Value = monthStart.AddMonths(1).AddDays(-1)
                dtpStartDate.Enabled = False
                dtpEndDate.Enabled = False
            Case 2 ' กำหนดช่วงวันที่เอง
                dtpStartDate.Enabled = True
                dtpEndDate.Enabled = True
            Case Else ' ทั้งหมด
                dtpStartDate.Enabled = False
                dtpEndDate.Enabled = False
        End Select
    End Sub

    Private Sub cmbPeriod_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriod.SelectedIndexChanged
        If _isInitializing Then Return
        ApplyPeriodSelection()
        LoadSummaryReports()
    End Sub

    Private Sub cmbDepartmentFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDepartmentFilter.SelectedIndexChanged
        If _isInitializing Then Return
        LoadSummaryReports()
    End Sub

    Private Sub cmbStatusFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStatusFilter.SelectedIndexChanged
        If _isInitializing Then Return
        LoadSummaryReports()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadSummaryReports()
    End Sub

    Private Sub LoadSummaryReports()
        Dim startDate As Date? = Nothing
        Dim endDate As Date? = Nothing

        If cmbPeriod.SelectedIndex <> 3 Then ' ไม่ใช่ "ทั้งหมด"
            If dtpStartDate.Value.Date > dtpEndDate.Value.Date Then
                MessageBox.Show("วันที่เริ่มต้นต้องไม่มากกว่าวันที่สิ้นสุด",
                                "ช่วงวันที่ไม่ถูกต้อง",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
                Return
            End If
            startDate = dtpStartDate.Value.Date
            endDate = dtpEndDate.Value.Date
        End If

        Dim departmentFilter As String = Nothing
        If cmbDepartmentFilter.SelectedIndex > 0 AndAlso cmbDepartmentFilter.SelectedItem IsNot Nothing Then
            departmentFilter = cmbDepartmentFilter.SelectedItem.ToString()
        End If

        Dim statusFilter As String = Nothing
        If cmbStatusFilter.SelectedIndex > 0 AndAlso cmbStatusFilter.SelectedItem IsNot Nothing Then
            statusFilter = cmbStatusFilter.SelectedItem.ToString()
        End If

        Try
            _currentReports = _reportRepository.GetByDateRange(startDate, endDate, departmentFilter, statusFilter)
            dgvSummary.DataSource = New BindingList(Of RepairReport)(_currentReports)

            If dgvSummary.Columns.Contains("RepairReportId") Then
                dgvSummary.Columns("RepairReportId").Visible = False
            End If

            SetColumn("ReportDate", "วันที่", 80, "d-MMM-yyyy")
            SetColumn("ReportTime", "เวลา", 60, "hh\:mm")
            SetColumn("Department", "แผนก", 105)
            SetColumn("Machine", "เครื่อง", 95)
            SetColumn("Symptom", "อาการ", 220)
            SetColumn("DurationMinutes", "เวลาที่ใช้ (นาที)", 85)
            SetColumn("Resolution", "วิธีแก้ไข", 200)
            SetColumn("Status", "สถานะ", 80)

            If dgvSummary.Columns.Contains("DurationMinutes") Then
                dgvSummary.Columns("DurationMinutes").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If

            UpdateSummaryLabel(_currentReports)

        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "โหลดรายงานไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetColumn(columnName As String, headerText As String, fillWeight As Single, Optional format As String = Nothing)
        If dgvSummary.Columns.Contains(columnName) Then
            Dim col = dgvSummary.Columns(columnName)
            col.HeaderText = headerText
            col.FillWeight = fillWeight
            If Not String.IsNullOrEmpty(format) Then
                col.DefaultCellStyle.Format = format
            End If
        End If
    End Sub

    Private Sub UpdateSummaryLabel(reports As List(Of RepairReport))
        If reports Is Nothing OrElse reports.Count = 0 Then
            lblSummary.Text = "รวมทั้งหมด: 0 รายการ | เวลาซ่อมรวม: 0 นาที"
            Return
        End If

        Dim totalMinutes As Integer = 0
        Dim statusCounts As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        For Each report In reports
            totalMinutes += report.DurationMinutes
            Dim status As String = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status.Trim())
            If statusCounts.ContainsKey(status) Then
                statusCounts(status) += 1
            Else
                statusCounts(status) = 1
            End If
        Next

        Dim parts As New List(Of String)()
        For Each statusName In MasterDataRepository.DefaultStatuses
            If statusCounts.ContainsKey(statusName) Then
                parts.Add($"{statusName} {statusCounts(statusName)}")
                statusCounts.Remove(statusName)
            End If
        Next
        For Each kvp In statusCounts
            parts.Add($"{kvp.Key} {kvp.Value}")
        Next

        lblSummary.Text = $"รวมทั้งหมด: {reports.Count} รายการ | เวลาซ่อมรวม: {totalMinutes} นาที | สถานะ: {String.Join(" • ", parts)}"
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If _currentReports Is Nothing OrElse _currentReports.Count = 0 Then
            MessageBox.Show("ไม่มีรายการแจ้งซ่อมให้ส่งออก",
                            "ไม่มีข้อมูล",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
            Return
        End If

        Dim suffix As String = If(
            cmbPeriod.SelectedIndex = 3,
            "ทั้งหมด_" & Date.Today.ToString("yyyyMMdd"),
            $"{dtpStartDate.Value:yyyyMMdd}_{dtpEndDate.Value:yyyyMMdd}")

        Using dialog As New SaveFileDialog()
            dialog.Title = "บันทึกรายงานสรุปเป็น Excel"
            dialog.Filter = "ไฟล์ Excel (*.xlsx)|*.xlsx"
            dialog.FileName = $"รายงานแจ้งซ่อม_{suffix}.xlsx"

            If dialog.ShowDialog() <> DialogResult.OK Then Return

            Try
                _csvExportService.ExportDailyReport(dialog.FileName, _currentReports)
                MessageBox.Show("ส่งออกไฟล์ Excel เรียบร้อยแล้ว",
                                "สำเร็จ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show(ex.Message,
                                "ส่งออกไม่สำเร็จ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

End Class

