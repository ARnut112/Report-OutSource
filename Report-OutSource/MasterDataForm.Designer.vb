<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MasterDataForm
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
        grpDepartments = New GroupBox()
        txtNewDepartment = New TextBox()
        btnAddDepartment = New Button()
        lstDepartments = New ListBox()
        btnRemoveDepartment = New Button()
        grpMachines = New GroupBox()
        txtNewMachine = New TextBox()
        btnAddMachine = New Button()
        lstMachines = New ListBox()
        btnRemoveMachine = New Button()
        lblStatus = New Label()
        btnClose = New Button()
        grpDepartments.SuspendLayout()
        grpMachines.SuspendLayout()
        SuspendLayout()
        '
        ' grpDepartments
        '
        grpDepartments.Controls.Add(txtNewDepartment)
        grpDepartments.Controls.Add(btnAddDepartment)
        grpDepartments.Controls.Add(lstDepartments)
        grpDepartments.Controls.Add(btnRemoveDepartment)
        grpDepartments.Location = New Point(16, 14)
        grpDepartments.Name = "grpDepartments"
        grpDepartments.Size = New Size(324, 420)
        grpDepartments.TabIndex = 0
        grpDepartments.TabStop = False
        grpDepartments.Text = "รายการแผนก (Department)"
        '
        ' txtNewDepartment
        '
        txtNewDepartment.Location = New Point(14, 26)
        txtNewDepartment.MaxLength = 100
        txtNewDepartment.Name = "txtNewDepartment"
        txtNewDepartment.PlaceholderText = "พิมพ์ชื่อแผนกแล้วกดเพิ่ม"
        txtNewDepartment.Size = New Size(216, 23)
        txtNewDepartment.TabIndex = 0
        '
        ' btnAddDepartment
        '
        btnAddDepartment.Location = New Point(236, 25)
        btnAddDepartment.Name = "btnAddDepartment"
        btnAddDepartment.Size = New Size(74, 25)
        btnAddDepartment.TabIndex = 1
        btnAddDepartment.Text = "เพิ่ม"
        btnAddDepartment.UseVisualStyleBackColor = True
        '
        ' lstDepartments
        '
        lstDepartments.FormattingEnabled = True
        lstDepartments.ItemHeight = 15
        lstDepartments.Location = New Point(14, 58)
        lstDepartments.Name = "lstDepartments"
        lstDepartments.Size = New Size(296, 304)
        lstDepartments.TabIndex = 2
        '
        ' btnRemoveDepartment
        '
        btnRemoveDepartment.BackColor = Color.Crimson
        btnRemoveDepartment.ForeColor = Color.White
        btnRemoveDepartment.Location = New Point(14, 374)
        btnRemoveDepartment.Name = "btnRemoveDepartment"
        btnRemoveDepartment.Size = New Size(296, 30)
        btnRemoveDepartment.TabIndex = 3
        btnRemoveDepartment.Text = "ลบแผนกที่เลือก"
        btnRemoveDepartment.UseVisualStyleBackColor = False
        '
        ' grpMachines
        '
        grpMachines.Controls.Add(txtNewMachine)
        grpMachines.Controls.Add(btnAddMachine)
        grpMachines.Controls.Add(lstMachines)
        grpMachines.Controls.Add(btnRemoveMachine)
        grpMachines.Location = New Point(356, 14)
        grpMachines.Name = "grpMachines"
        grpMachines.Size = New Size(324, 420)
        grpMachines.TabIndex = 1
        grpMachines.TabStop = False
        grpMachines.Text = "รายการเครื่อง (กรุณาเลือกแผนกทางซ้ายก่อน)"
        '
        ' txtNewMachine
        '
        txtNewMachine.Enabled = False
        txtNewMachine.Location = New Point(14, 26)
        txtNewMachine.MaxLength = 100
        txtNewMachine.Name = "txtNewMachine"
        txtNewMachine.PlaceholderText = "พิมพ์ชื่อเครื่องแล้วกดเพิ่ม"
        txtNewMachine.Size = New Size(216, 23)
        txtNewMachine.TabIndex = 0
        '
        ' btnAddMachine
        '
        btnAddMachine.Enabled = False
        btnAddMachine.Location = New Point(236, 25)
        btnAddMachine.Name = "btnAddMachine"
        btnAddMachine.Size = New Size(74, 25)
        btnAddMachine.TabIndex = 1
        btnAddMachine.Text = "เพิ่ม"
        btnAddMachine.UseVisualStyleBackColor = True
        '
        ' lstMachines
        '
        lstMachines.Enabled = False
        lstMachines.FormattingEnabled = True
        lstMachines.ItemHeight = 15
        lstMachines.Location = New Point(14, 58)
        lstMachines.Name = "lstMachines"
        lstMachines.Size = New Size(296, 304)
        lstMachines.TabIndex = 2
        '
        ' btnRemoveMachine
        '
        btnRemoveMachine.BackColor = Color.Crimson
        btnRemoveMachine.Enabled = False
        btnRemoveMachine.ForeColor = Color.White
        btnRemoveMachine.Location = New Point(14, 374)
        btnRemoveMachine.Name = "btnRemoveMachine"
        btnRemoveMachine.Size = New Size(296, 30)
        btnRemoveMachine.TabIndex = 3
        btnRemoveMachine.Text = "ลบเครื่องที่เลือก"
        btnRemoveMachine.UseVisualStyleBackColor = False
        '
        ' lblStatus
        '
        lblStatus.ForeColor = Color.DimGray
        lblStatus.Location = New Point(16, 444)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(560, 34)
        lblStatus.TabIndex = 2
        lblStatus.Text = "รายการแผนกและเครื่องจะถูกบันทึกลงฐานข้อมูล SQL Server ทันทีเมื่อกดเพิ่มหรือลบ"
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnClose
        '
        btnClose.DialogResult = DialogResult.Cancel
        btnClose.Location = New Point(586, 446)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(94, 30)
        btnClose.TabIndex = 3
        btnClose.Text = "ปิด"
        btnClose.UseVisualStyleBackColor = True
        '
        ' MasterDataForm
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnClose
        ClientSize = New Size(696, 490)
        Controls.Add(btnClose)
        Controls.Add(lblStatus)
        Controls.Add(grpMachines)
        Controls.Add(grpDepartments)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "MasterDataForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "จัดการข้อมูลหลัก (แผนก / เครื่อง)"
        grpDepartments.ResumeLayout(False)
        grpDepartments.PerformLayout()
        grpMachines.ResumeLayout(False)
        grpMachines.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpDepartments As GroupBox
    Friend WithEvents txtNewDepartment As TextBox
    Friend WithEvents btnAddDepartment As Button
    Friend WithEvents lstDepartments As ListBox
    Friend WithEvents btnRemoveDepartment As Button
    Friend WithEvents grpMachines As GroupBox
    Friend WithEvents txtNewMachine As TextBox
    Friend WithEvents btnAddMachine As Button
    Friend WithEvents lstMachines As ListBox
    Friend WithEvents btnRemoveMachine As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnClose As Button

End Class

