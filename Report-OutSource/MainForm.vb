Imports System.ComponentModel

Public Class MainForm

    Private Shared ReadOnly ThaiCulture As Globalization.CultureInfo =
        Globalization.CultureInfo.GetCultureInfo("th-TH")

    Private ReadOnly _repository As New RepairReportRepository()
    Private ReadOnly _masterDataRepository As New MasterDataRepository()
    Private ReadOnly _csvExportService As New CsvExportService()
    Private ReadOnly _clockTimer As New System.Windows.Forms.Timer()
    Private ReadOnly _autoSendTimer As New System.Windows.Forms.Timer()
    Private _isAutoSending As Boolean = False
    Private _selectedRepairReportId As Integer = 0
    Private _machinesByDepartment As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)
    Private _isUpdatingDropdowns As Boolean = False

    Private Sub LoadCustomDropdowns()
        Dim departments As New List(Of String)()
        Dim machinesMap As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)

        Try
            machinesMap = _masterDataRepository.GetAllMachinesByDepartment()
            departments.AddRange(machinesMap.Keys)
        Catch ex As Exception
            ' หากยังไม่ได้สร้างตาราง dbo.Departments / dbo.Machines ให้คงค่าว่างและอนุญาตให้พิมพ์เองได้
        End Try

        _machinesByDepartment = machinesMap

        Dim currentDept As String = cmbDepartment.Text
        Dim currentMachine As String = cmbMachine.Text
        Dim currentStatus As String = GetSelectedStatus()

        _isUpdatingDropdowns = True
        Try
            cmbDepartment.BeginUpdate()
            cmbDepartment.Items.Clear()
            For Each dept In departments
                cmbDepartment.Items.Add(dept)
            Next
            cmbDepartment.Text = currentDept
            cmbDepartment.EndUpdate()

            cmbStatus.BeginUpdate()
            cmbStatus.Items.Clear()
            For Each statusName In _masterDataRepository.GetStatuses()
                cmbStatus.Items.Add(statusName)
            Next
            SetSelectedStatus(currentStatus)
            cmbStatus.EndUpdate()
        Finally
            _isUpdatingDropdowns = False
        End Try

        RefreshMachinesForDepartment(currentDept, currentMachine)
    End Sub

    Private Sub RefreshMachinesForDepartment(department As String, Optional preserveMachineText As String = Nothing)
        Dim deptKey As String = If(department, String.Empty).Trim()
        Dim targetList As List(Of String) = Nothing

        If Not String.IsNullOrEmpty(deptKey) Then
            _machinesByDepartment.TryGetValue(deptKey, targetList)
        End If

        cmbMachine.BeginUpdate()
        Try
            cmbMachine.Items.Clear()
            If targetList IsNot Nothing Then
                For Each machine In targetList
                    cmbMachine.Items.Add(machine)
                Next
            End If

            If preserveMachineText IsNot Nothing Then
                cmbMachine.Text = preserveMachineText
            Else
                cmbMachine.Text = String.Empty
            End If
        Finally
            cmbMachine.EndUpdate()
        End Try
    End Sub

    Private Sub cmbDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDepartment.SelectedIndexChanged
        If _isUpdatingDropdowns Then Return
        RefreshMachinesForDepartment(cmbDepartment.Text)
    End Sub

    Private Sub cmbDepartment_TextChanged(sender As Object, e As EventArgs) Handles cmbDepartment.TextChanged
        If _isUpdatingDropdowns Then Return
        RefreshMachinesForDepartment(cmbDepartment.Text, cmbMachine.Text)
    End Sub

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

        If String.IsNullOrWhiteSpace(cmbDepartment.Text) OrElse
       String.IsNullOrWhiteSpace(cmbMachine.Text) OrElse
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
            .Department = cmbDepartment.Text.Trim(),
            .Machine = cmbMachine.Text.Trim(),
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

        Dim selectedDept As String = Convert.ToString(selectedRow.Cells("Department").Value)
        Dim selectedMachine As String = Convert.ToString(selectedRow.Cells("Machine").Value)

        _isUpdatingDropdowns = True
        Try
            cmbDepartment.Text = selectedDept
        Finally
            _isUpdatingDropdowns = False
        End Try
        RefreshMachinesForDepartment(selectedDept, selectedMachine)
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
        lblCurrentDateTime.Text = DateTime.Now.ToString("d MMMM yyyy เวลา HH:mm:ss", ThaiCulture)
    End Sub

    Private Sub MainForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        _clockTimer.Stop()
        _clockTimer.Dispose()
        _autoSendTimer.Stop()
        _autoSendTimer.Dispose()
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

        cmbDepartment.MaxLength = 100
        cmbMachine.MaxLength = 100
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

        _autoSendTimer.Interval = 30000
        AddHandler _autoSendTimer.Tick, Async Sub()
                                            Await CheckAndRunAutoSendAsync()
                                        End Sub
        _autoSendTimer.Start()

        LoadCustomDropdowns()
        SetSelectedStatus("รับแจ้ง")
        LoadReports()

    End Sub

    Private Async Function CheckAndRunAutoSendAsync() As Task
        If _isAutoSending Then Return

        Dim loadError As String = String.Empty
        Dim settings As LineSettings = LineSettingsService.TryLoadSettings(loadError)
        If Not String.IsNullOrEmpty(loadError) OrElse Not settings.AutoSendEnabled Then Return
        If String.IsNullOrWhiteSpace(settings.TargetId) OrElse
           String.IsNullOrWhiteSpace(settings.ProtectedChannelAccessTokenBase64) Then Return

        Dim todayKey As String = Date.Today.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
        If String.Equals(settings.LastAutoSentDate, todayKey, StringComparison.OrdinalIgnoreCase) Then Return

        Dim scheduledTime As TimeSpan
        If Not TimeSpan.TryParseExact(settings.AutoSendTime, "hh\:mm", Globalization.CultureInfo.InvariantCulture, scheduledTime) Then
            Return
        End If

        If DateTime.Now.TimeOfDay < scheduledTime Then Return

        _isAutoSending = True
        Try
            Dim targetReportDate As Date = Date.Today.AddDays(settings.AutoSendReportDayOffset)
            Dim reports As List(Of RepairReport) = _repository.GetByDate(targetReportDate)
            Dim result = Await LineMessagingService.SendDailyReportAsync(targetReportDate, reports)

            If result.Success Then
                LineSettingsService.MarkAutoSent(Date.Today)
            End If
        Catch
            ' จะลองใหม่อัตโนมัติในรอบถัดไปของ timer
        Finally
            _isAutoSending = False
        End Try
    End Function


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
        If String.IsNullOrWhiteSpace(cmbDepartment.Text) OrElse
           String.IsNullOrWhiteSpace(cmbMachine.Text) OrElse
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
                .Department = cmbDepartment.Text.Trim(),
                .Machine = cmbMachine.Text.Trim(),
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
        LoadCustomDropdowns()
        LoadReports()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    Private Sub mnuExportExcel_Click(sender As Object, e As EventArgs) Handles mnuExportExcel.Click
        btnExportCsv.PerformClick()
    End Sub

    Private Async Sub SendDailySummaryToLineAsync()
        btnSendLine.Enabled = False
        mnuSendLine.Enabled = False

        Try
            Dim reports = _repository.GetByDate(dtpReportDate.Value.Date)
            If reports.Count = 0 Then
                MessageBox.Show("วันที่เลือกไม่มีรายการแจ้งซ่อมให้ส่งเข้า LINE",
                                "ไม่มีข้อมูล",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                Return
            End If

            Dim result = Await LineMessagingService.SendDailyReportAsync(dtpReportDate.Value.Date, reports)
            If result.Success Then
                MessageBox.Show(result.Message,
                                "สำเร็จ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            Else
                MessageBox.Show(result.Message,
                                "ส่งเข้า LINE ไม่สำเร็จ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "ส่งเข้า LINE ไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        Finally
            btnSendLine.Enabled = True
            mnuSendLine.Enabled = True
        End Try
    End Sub

    Private Sub btnSendLine_Click(sender As Object, e As EventArgs) Handles btnSendLine.Click
        SendDailySummaryToLineAsync()
    End Sub

    Private Sub mnuSendLine_Click(sender As Object, e As EventArgs) Handles mnuSendLine.Click
        SendDailySummaryToLineAsync()
    End Sub

    Private Sub mnuLineSettings_Click(sender As Object, e As EventArgs) Handles mnuLineSettings.Click
        Using lineForm As New LineSettingsForm()
            lineForm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub mnuAllReports_Click(sender As Object, e As EventArgs) Handles mnuAllReports.Click
        Using summaryForm As New ReportSummaryForm()
            summaryForm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub mnuExit_Click(sender As Object, e As EventArgs) Handles mnuExit.Click
        Close()
    End Sub

    Private Sub mnuDatabaseSettings_Click(sender As Object, e As EventArgs) Handles mnuDatabaseSettings.Click
        Using settingsForm As New DatabaseSettingsForm()
            If settingsForm.ShowDialog(Me) = DialogResult.OK Then
                LoadCustomDropdowns()
                LoadReports()
            End If
        End Using
    End Sub

    Private Sub mnuManageDepartmentsMachines_Click(sender As Object, e As EventArgs) Handles mnuManageDepartmentsMachines.Click
        Using masterDataForm As New MasterDataForm()
            masterDataForm.ShowDialog(Me)
            If masterDataForm.DataChanged Then
                LoadCustomDropdowns()
            End If
        End Using
    End Sub

    Private Sub mnuUsageGuide_Click(sender As Object, e As EventArgs) Handles mnuUsageGuide.Click
        MessageBox.Show(
            "1. ไปที่เมนู 'ตั้งค่า' → 'ตั้งค่าการเชื่อมต่อฐานข้อมูล...' เพื่อกำหนด SQL Server และสร้างสคริปต์ตารางสำหรับรันใน SSMS" & Environment.NewLine &
            "2. ไปที่เมนู 'ข้อมูลหลัก' → 'จัดการแผนก / เครื่อง...' เพื่อเพิ่มรายชื่อแผนกและเครื่องแยกตามแต่ละแผนก" & Environment.NewLine &
            "3. ในหน้าหลัก เลือกแผนกเพื่อกรองรายการเครื่อง เลือกสถานะ แล้วกด 'บันทึกรายการ'" & Environment.NewLine &
            "4. ไปที่เมนู 'ไฟล์' → 'ส่งออกรายงาน Excel (.xlsx)' เพื่อบันทึกรายงานประจำวัน",
            "วิธีตั้งค่าและใช้งานเบื้องต้น",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
    End Sub

    Private Sub mnuAbout_Click(sender As Object, e As EventArgs) Handles mnuAbout.Click
        MessageBox.Show(
            "ระบบบันทึกรายงานแจ้งซ่อม (Report-OutSource)" & Environment.NewLine &
            "รองรับ SQL Server (Microsoft.Data.SqlClient) และการส่งออกไฟล์ Excel (.xlsx)",
            "เกี่ยวกับโปรแกรม",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
    End Sub

    Private Sub ClearInputs()
        _selectedRepairReportId = 0
        dgvReports.ClearSelection()
        dtpReportTime.Value = DateTime.Today
        _isUpdatingDropdowns = True
        Try
            cmbDepartment.Text = String.Empty
        Finally
            _isUpdatingDropdowns = False
        End Try
        RefreshMachinesForDepartment(String.Empty)
        txtSymptom.Clear()
        nudDurationMinutes.Value = 0
        txtResolution.Clear()
        SetSelectedStatus("รับแจ้ง")
        cmbDepartment.Focus()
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

End Class