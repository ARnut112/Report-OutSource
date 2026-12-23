Imports System.ComponentModel

Public Class MainForm

    Private ReadOnly _repository As New RepairReportRepository()
    Private ReadOnly _csvExportService As New CsvExportService()
    Private ReadOnly _clockTimer As New System.Windows.Forms.Timer()
    Private _selectedRepairReportId As Integer = 0

    Private Function GetSelectedStatus() As String
        If cmbStatus.SelectedItem IsNot Nothing Then
            Return cmbStatus.SelectedItem.ToString()
        End If
        Return "รับแจ้ง"
    End Function

    Private Sub SetSelectedStatus(status As String)
        Dim target As String = If(String.IsNullOrWhiteSpace(status), "รับแจ้ง", status.Trim())
        Dim index As Integer = cmbStatus.Items.IndexOf(target)
        If index >= 0 Then
            cmbStatus.SelectedIndex = index
        ElseIf cmbStatus.Items.Count > 0 Then
            cmbStatus.SelectedIndex = 0
        End If
    End Sub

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
            .Resolution = txtResolution.Text.Trim(),
            .Status = GetSelectedStatus()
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

        If e.RowIndex < 0 OrElse e.RowIndex >= dgvReports.Rows.Count Then Return

        Dim selectedRow = dgvReports.Rows(e.RowIndex)

        Dim idValue = selectedRow.Cells("RepairReportId").Value
        If idValue Is Nothing OrElse Convert.IsDBNull(idValue) Then Return
        _selectedRepairReportId = Convert.ToInt32(idValue)

        Dim dateValue = selectedRow.Cells("ReportDate").Value
        If dateValue IsNot Nothing AndAlso Not Convert.IsDBNull(dateValue) Then
            dtpReportDate.Value = Convert.ToDateTime(dateValue)
        End If

        Dim rawTime = selectedRow.Cells("ReportTime").Value
        If TypeOf rawTime Is TimeSpan Then
            dtpReportTime.Value = Date.Today.Add(CType(rawTime, TimeSpan))
        Else
            dtpReportTime.Value = Date.Today
        End If

        txtDepartment.Text = Convert.ToString(selectedRow.Cells("Department").Value)
        txtMachine.Text = Convert.ToString(selectedRow.Cells("Machine").Value)
        txtSymptom.Text = Convert.ToString(selectedRow.Cells("Symptom").Value)

        Dim durationValue = selectedRow.Cells("DurationMinutes").Value
        Dim minutes As Decimal = If(durationValue Is Nothing OrElse Convert.IsDBNull(durationValue), 0D, Convert.ToDecimal(durationValue))
        nudDurationMinutes.Value = Math.Clamp(minutes, nudDurationMinutes.Minimum, nudDurationMinutes.Maximum)

        txtResolution.Text = Convert.ToString(selectedRow.Cells("Resolution").Value)

        If dgvReports.Columns.Contains("Status") Then
            SetSelectedStatus(Convert.ToString(selectedRow.Cells("Status").Value))
        End If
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

        txtDepartment.MaxLength = 100
        txtMachine.MaxLength = 100
        txtSymptom.MaxLength = 1000
        txtResolution.MaxLength = 1000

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

        SetSelectedStatus("รับแจ้ง")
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
            SetColumnHeader("Status", "สถานะ")

            _selectedRepairReportId = 0
            dgvReports.ClearSelection()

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
                .Resolution = txtResolution.Text.Trim(),
                .Status = GetSelectedStatus()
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

    Private Sub btnDatabaseSettings_Click(sender As Object, e As EventArgs) Handles btnDatabaseSettings.Click
        Using settingsForm As New DatabaseSettingsForm()
            If settingsForm.ShowDialog(Me) = DialogResult.OK Then
                LoadReports()
            End If
        End Using
    End Sub

    Private Sub ClearInputs()
        _selectedRepairReportId = 0
        dgvReports.ClearSelection()
        dtpReportTime.Value = DateTime.Today
        txtDepartment.Clear()
        txtMachine.Clear()
        txtSymptom.Clear()
        nudDurationMinutes.Value = 0
        txtResolution.Clear()
        SetSelectedStatus("รับแจ้ง")
        txtDepartment.Focus()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _selectedRepairReportId <= 0 OrElse dgvReports.SelectedRows.Count = 0 Then
            MessageBox.Show("กรุณาเลือกแถวที่ต้องการลบจากตารางก่อน",
                            "ยังไม่ได้เลือกรายการ",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim repairReportId As Integer = _selectedRepairReportId

        Dim answer = MessageBox.Show(
            "ต้องการลบรายการที่เลือกหรือไม่?",
            "ยืนยันการลบ",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If answer <> DialogResult.Yes Then Return

        Try
            _repository.Delete(repairReportId)
            LoadReports()
            ClearInputs()

            MessageBox.Show("ลบรายการเรียบร้อยแล้ว",
                            "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show(ex.Message, "ลบไม่สำเร็จ",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lblCurrentDateTime_Click(sender As Object, e As EventArgs) Handles lblCurrentDateTime.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub lblDate_Click(sender As Object, e As EventArgs) Handles lblDate.Click

    End Sub
End Class