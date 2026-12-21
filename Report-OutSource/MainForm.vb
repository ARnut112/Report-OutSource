Imports System.ComponentModel

Public Class MainForm

    Private ReadOnly _repository As New RepairReportRepository()
    Private ReadOnly _csvExportService As New CsvExportService()
    Private ReadOnly _clockTimer As New System.Windows.Forms.Timer()
    Private _selectedRepairReportId As Integer = 0

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If _selectedRepairReportId <= 0 Then
            MessageBox.Show("กรุณาเลือกแถวที่ต้องการแก้ไขจากตารางก่อน",
                        "ยังไม่ได้เลือกรายการ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtDepartment.Text) OrElse
       String.IsNullOrWhiteSpace(txtMachine.Text) OrElse
       String.IsNullOrWhiteSpace(txtSymptom.Text) OrElse
       String.IsNullOrWhiteSpace(txtResolution.Text) Then

            MessageBox.Show("กรุณากรอกข้อมูลให้ครบ",
                        "ข้อมูลไม่ครบ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim report As New RepairReport With {
            .RepairReportId = _selectedRepairReportId,
            .ReportDate = dtpReportDate.Value.Date,
            .ReportTime = dtpReportTime.Value.TimeOfDay,
            .Department = txtDepartment.Text.Trim(),
            .Machine = txtMachine.Text.Trim(),
            .Symptom = txtSymptom.Text.Trim(),
            .DurationMinutes = CInt(nudDurationMinutes.Value),
            .Resolution = txtResolution.Text.Trim()
        }

            _repository.Update(report)
            LoadReports()
            ClearInputs()
            _selectedRepairReportId = 0

            MessageBox.Show("แก้ไขรายการเรียบร้อยแล้ว",
                        "สำเร็จ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show(ex.Message,
                        "แก้ไขไม่สำเร็จ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvReports_CellClick(
    sender As Object,
    e As DataGridViewCellEventArgs
) Handles dgvReports.CellClick

        If e.RowIndex < 0 Then Return

        Dim selectedRow = dgvReports.Rows(e.RowIndex)

        _selectedRepairReportId =
        Convert.ToInt32(selectedRow.Cells("RepairReportId").Value)

        dtpReportDate.Value =
        Convert.ToDateTime(selectedRow.Cells("ReportDate").Value)

        Dim timeValue As TimeSpan =
        CType(selectedRow.Cells("ReportTime").Value, TimeSpan)
        dtpReportTime.Value = Date.Today.Add(timeValue)

        txtDepartment.Text =
        Convert.ToString(selectedRow.Cells("Department").Value)
        txtMachine.Text =
        Convert.ToString(selectedRow.Cells("Machine").Value)
        txtSymptom.Text =
        Convert.ToString(selectedRow.Cells("Symptom").Value)
        nudDurationMinutes.Value =
        Convert.ToDecimal(selectedRow.Cells("DurationMinutes").Value)
        txtResolution.Text =
        Convert.ToString(selectedRow.Cells("Resolution").Value)
    End Sub

    Private Sub UpdateCurrentDateTime()
        lblCurrentDateTime.Text =
       DateTime.Now.ToString("d MMMM yyyy เวลา HH:mm:ss",
                                             New Globalization.CultureInfo("th-TH"))
    End Sub

    Private Sub MainForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        _clockTimer.Stop()
        _clockTimer.Dispose()
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
        Try
            Dim reports = _repository.GetByDate(dtpReportDate.Value.Date)

            If reports.Count = 0 Then
                MessageBox.Show("วันที่เลือกไม่มีรายการแจ้งซ่อมให้ส่งออก",
                            "ไม่มีข้อมูล",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
                Return
            End If

            Using dialog As New SaveFileDialog()
                dialog.Title = "บันทึกรายงานแจ้งซ่อมเป็น Excel"
                dialog.Filter = "ไฟล์ Excel (*.xlsx)|*.xlsx"
                dialog.FileName = "รายงานแจ้งซ่อม_" &
    dtpReportDate.Value.ToString("yyyyMMdd") & ".xlsx"

                If dialog.ShowDialog() <> DialogResult.OK Then Return

                _csvExportService.ExportDailyReport(dialog.FileName, reports)

                MessageBox.Show("ส่งออกไฟล์ Excel เรียบร้อยแล้ว",
                "สำเร็จ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message,
                        "ส่งออกไม่สำเร็จ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpReportTime.Format = DateTimePickerFormat.Time
        dtpReportTime.ShowUpDown = True

        nudDurationMinutes.Minimum = 0
        nudDurationMinutes.Maximum = 1440

        dgvReports.ReadOnly = True
        dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReports.MultiSelect = False
        dgvReports.AllowUserToAddRows = False
        dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        UpdateCurrentDateTime()

        _clockTimer.Interval = 1000
        AddHandler _clockTimer.Tick, Sub()
                                         UpdateCurrentDateTime()
                                     End Sub
        _clockTimer.Start()

        LoadReports()

    End Sub


    Private Sub LoadReports()
        Try
            Dim reports = _repository.GetByDate(dtpReportDate.Value.Date)
            dgvReports.DataSource = New BindingList(Of RepairReport)(reports)

            If dgvReports.Columns.Contains("RepairReportId") Then
                dgvReports.Columns("RepairReportId").Visible = False
            End If

            SetColumnHeader("ReportDate", "วันที่")
            SetColumnHeader("ReportTime", "เวลา")
            SetColumnHeader("Department", "แผนก")
            SetColumnHeader("Machine", "เครื่อง")
            SetColumnHeader("Symptom", "อาการ")
            SetColumnHeader("DurationMinutes", "เวลาที่ใช้ (นาที)")
            SetColumnHeader("Resolution", "วิธีแก้ไข")

        Catch ex As Exception
            MessageBox.Show(ex.Message, "โหลดข้อมูลไม่สำเร็จ",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetColumnHeader(columnName As String, headerText As String)
        If dgvReports.Columns.Contains(columnName) Then
            dgvReports.Columns(columnName).HeaderText = headerText
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtDepartment.Text) OrElse
           String.IsNullOrWhiteSpace(txtMachine.Text) OrElse
           String.IsNullOrWhiteSpace(txtSymptom.Text) OrElse
           String.IsNullOrWhiteSpace(txtResolution.Text) Then

            MessageBox.Show("กรุณากรอกแผนก เครื่อง อาการ และวิธีแก้ไขให้ครบ",
                            "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim report As New RepairReport With {
                .ReportDate = dtpReportDate.Value.Date,
                .ReportTime = dtpReportTime.Value.TimeOfDay,
                .Department = txtDepartment.Text.Trim(),
                .Machine = txtMachine.Text.Trim(),
                .Symptom = txtSymptom.Text.Trim(),
                .DurationMinutes = CInt(nudDurationMinutes.Value),
                .Resolution = txtResolution.Text.Trim()
            }

            _repository.Add(report)
            LoadReports()
            ClearInputs()

            MessageBox.Show("บันทึกรายการแจ้งซ่อมเรียบร้อยแล้ว",
                            "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show(ex.Message, "บันทึกไม่สำเร็จ",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadReports()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    Private Sub ClearInputs()
        dtpReportTime.Value = DateTime.Today
        txtDepartment.Clear()
        txtMachine.Clear()
        txtSymptom.Clear()
        nudDurationMinutes.Value = 0
        txtResolution.Clear()
        txtDepartment.Focus()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvReports.CurrentRow Is Nothing Then
            MessageBox.Show("กรุณาเลือกรายการในตารางก่อน",
                            "ยังไม่ได้เลือกรายการ",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idValue As Object = dgvReports.CurrentRow.Cells("RepairReportId").Value
        Dim repairReportId As Integer = Convert.ToInt32(idValue)

        Dim answer = MessageBox.Show(
            "ต้องการลบรายการที่เลือกหรือไม่?",
            "ยืนยันการลบ",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If answer <> DialogResult.Yes Then Return

        Try
            _repository.Delete(repairReportId)
            LoadReports()

            MessageBox.Show("ลบรายการเรียบร้อยแล้ว",
                            "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show(ex.Message, "ลบไม่สำเร็จ",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class