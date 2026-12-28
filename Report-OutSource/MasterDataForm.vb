Imports System.ComponentModel
Imports Microsoft.Data.SqlClient

Public Class MasterDataForm

    Private ReadOnly _masterDataRepository As IMasterDataRepository = RepositoryFactory.CreateMasterDataRepository()

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DataChanged As Boolean = False

    Private Sub MasterDataForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDepartmentsFromDatabase()
    End Sub

    Private Function GetSelectedDepartmentName() As String
        If lstDepartments.SelectedItem Is Nothing Then
            Return String.Empty
        End If
        Return lstDepartments.SelectedItem.ToString().Trim()
    End Function

    Private Sub RefreshMachineControlsState()
        Dim selectedDept As String = GetSelectedDepartmentName()
        Dim hasDept As Boolean = Not String.IsNullOrEmpty(selectedDept)

        txtNewMachine.Enabled = hasDept
        btnAddMachine.Enabled = hasDept
        lstMachines.Enabled = hasDept
        btnRemoveMachine.Enabled = hasDept

        If Not hasDept Then
            grpMachines.Text = "รายการเครื่อง (กรุณาเลือกแผนกทางซ้ายก่อน)"
            lstMachines.Items.Clear()
        Else
            grpMachines.Text = $"รายการเครื่องของแผนก: {selectedDept}"
        End If
    End Sub

    Private Sub LoadDepartmentsFromDatabase(Optional selectDepartment As String = Nothing)
        lstDepartments.Items.Clear()
        lstMachines.Items.Clear()

        Try
            Dim departments = _masterDataRepository.GetDepartments()
            For Each dept In departments
                lstDepartments.Items.Add(dept)
            Next

            lblStatus.ForeColor = Color.DimGray
            lblStatus.Text = $"โหลดแผนกจากฐานข้อมูลแล้ว ({departments.Count} แผนก) — การเพิ่ม/ลบจะบันทึกลง SQL Server ทันที"

            If Not String.IsNullOrEmpty(selectDepartment) Then
                Dim idx = lstDepartments.Items.IndexOf(selectDepartment)
                If idx >= 0 Then
                    lstDepartments.SelectedIndex = idx
                    Return
                End If
            End If

            If lstDepartments.Items.Count > 0 Then
                lstDepartments.SelectedIndex = 0
            Else
                RefreshMachineControlsState()
            End If

        Catch ex As SqlException When ex.Number = 208
            RefreshMachineControlsState()
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = "ยังไม่พบตาราง dbo.Departments / dbo.Machines กรุณาไปที่เมนู 'ตั้งค่า' → 'สร้างสคริปต์' เพื่อนำไปรันใน SSMS ก่อน"
        Catch ex As Exception
            RefreshMachineControlsState()
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = "ไม่สามารถโหลดแผนกจากฐานข้อมูลได้ กรุณาตรวจสอบการเชื่อมต่อฐานข้อมูล"
        End Try
    End Sub

    Private Sub LoadMachinesForSelectedDepartment()
        RefreshMachineControlsState()
        Dim selectedDept As String = GetSelectedDepartmentName()
        If String.IsNullOrEmpty(selectedDept) Then Return

        lstMachines.Items.Clear()
        Try
            Dim machines = _masterDataRepository.GetMachinesByDepartment(selectedDept)
            For Each machine In machines
                lstMachines.Items.Add(machine)
            Next
        Catch ex As SqlException When ex.Number = 208
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = "ยังไม่พบตาราง dbo.Machines กรุณารันสคริปต์สร้างตารางใน SSMS ก่อน"
        Catch ex As Exception
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = "ไม่สามารถโหลดรายการเครื่องจากฐานข้อมูลได้"
        End Try
    End Sub

    Private Sub lstDepartments_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDepartments.SelectedIndexChanged
        LoadMachinesForSelectedDepartment()
    End Sub

    Private Sub btnAddDepartment_Click(sender As Object, e As EventArgs) Handles btnAddDepartment.Click
        Dim value As String = txtNewDepartment.Text.Trim()
        Try
            _masterDataRepository.AddDepartment(value)
            DataChanged = True
            txtNewDepartment.Clear()
            LoadDepartmentsFromDatabase(value)
            txtNewMachine.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "เพิ่มแผนกไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnRemoveDepartment_Click(sender As Object, e As EventArgs) Handles btnRemoveDepartment.Click
        Dim selectedDept As String = GetSelectedDepartmentName()
        If String.IsNullOrEmpty(selectedDept) Then
            MessageBox.Show("กรุณาเลือกแผนกที่ต้องการลบก่อน",
                            "ยังไม่ได้เลือกรายการ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        Dim machineCount As Integer = lstMachines.Items.Count
        Dim prompt As String = If(
            machineCount > 0,
            $"แผนก '{selectedDept}' มีรายการเครื่องอยู่ {machineCount} รายการ ต้องการลบแผนกพร้อมรายการเครื่องทั้งหมดนี้หรือไม่?",
            $"ต้องการลบแผนก '{selectedDept}' หรือไม่?")

        Dim confirm = MessageBox.Show(prompt, "ยืนยันการลบแผนก", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then Return

        Try
            _masterDataRepository.DeleteDepartment(selectedDept)
            DataChanged = True
            LoadDepartmentsFromDatabase()
        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "ลบแผนกไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnAddMachine_Click(sender As Object, e As EventArgs) Handles btnAddMachine.Click
        Dim selectedDept As String = GetSelectedDepartmentName()
        Dim machineName As String = txtNewMachine.Text.Trim()

        Try
            _masterDataRepository.AddMachine(selectedDept, machineName)
            DataChanged = True
            txtNewMachine.Clear()
            LoadMachinesForSelectedDepartment()
            txtNewMachine.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "เพิ่มเครื่องไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnRemoveMachine_Click(sender As Object, e As EventArgs) Handles btnRemoveMachine.Click
        Dim selectedDept As String = GetSelectedDepartmentName()
        If String.IsNullOrEmpty(selectedDept) Then
            MessageBox.Show("กรุณาเลือกแผนกทางซ้ายก่อนลบเครื่อง",
                            "ยังไม่ได้เลือกแผนก",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        If lstMachines.SelectedItem Is Nothing Then
            MessageBox.Show("กรุณาเลือกเครื่องที่ต้องการลบก่อน",
                            "ยังไม่ได้เลือกรายการ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        Dim machineName As String = lstMachines.SelectedItem.ToString().Trim()
        Try
            _masterDataRepository.DeleteMachine(selectedDept, machineName)
            DataChanged = True
            LoadMachinesForSelectedDepartment()
        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "ลบเครื่องไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

End Class

