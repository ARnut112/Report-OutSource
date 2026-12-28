Public Class DatabaseSettingsForm

    Private _loadedProtectedPasswordBase64 As String = String.Empty
    Private _loadedUseWindowsAuth As Boolean = True
    Private _loadedProtectedSupabaseKeyBase64 As String = String.Empty

    Private Sub DatabaseSettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSettingsPath.Text = "ไฟล์ตั้งค่า: " & DatabaseSettingsService.SettingsFilePath

        Dim loadError As String = String.Empty
        Dim settings As DatabaseSettings = DatabaseSettingsService.TryLoadSettings(loadError)

        txtServer.Text = settings.Server
        txtDatabase.Text = settings.DatabaseName
        rbWindowsAuth.Checked = settings.UseWindowsAuth
        rbSqlAuth.Checked = Not settings.UseWindowsAuth
        txtUsername.Text = settings.Username
        _loadedProtectedPasswordBase64 = settings.ProtectedPasswordBase64
        _loadedUseWindowsAuth = settings.UseWindowsAuth

        txtSupabaseUrl.Text = settings.SupabaseUrl
        _loadedProtectedSupabaseKeyBase64 = settings.ProtectedSupabaseApiKeyBase64

        cmbProvider.SelectedIndex = If(
            String.Equals(settings.Provider, DatabaseSettings.ProviderSupabase, StringComparison.OrdinalIgnoreCase),
            1, 0)

        UpdateProviderView()
        UpdateAuthControls()

        If Not String.IsNullOrEmpty(loadError) Then
            lblTestStatus.ForeColor = Color.DarkOrange
            lblTestStatus.Text = loadError
        ElseIf Not DatabaseSettingsService.HasSavedSettings() Then
            lblTestStatus.ForeColor = Color.DimGray
            lblTestStatus.Text = "ยังไม่มีไฟล์ตั้งค่า — แสดงค่าเริ่มต้นของระบบ"
        ElseIf IsSupabaseSelected() AndAlso Not String.IsNullOrEmpty(_loadedProtectedSupabaseKeyBase64) Then
            lblTestStatus.ForeColor = Color.DimGray
            lblTestStatus.Text = "มี Supabase API Key ที่บันทึกไว้แล้ว (เว้นว่างได้หากไม่ต้องการเปลี่ยน)"
        ElseIf Not IsSupabaseSelected() AndAlso Not settings.UseWindowsAuth AndAlso Not String.IsNullOrEmpty(_loadedProtectedPasswordBase64) Then
            lblTestStatus.ForeColor = Color.DimGray
            lblTestStatus.Text = "มีรหัสผ่านที่บันทึกไว้แล้ว (เว้นว่างช่อง Password ได้หากไม่ต้องการเปลี่ยน)"
        End If
    End Sub

    Private Function IsSupabaseSelected() As Boolean
        Return cmbProvider.SelectedIndex = 1
    End Function

    Private Sub UpdateProviderView()
        Dim useSupabase As Boolean = IsSupabaseSelected()
        grpConnection.Visible = Not useSupabase
        grpSupabase.Visible = useSupabase

        grpScript.Text = If(
            useSupabase,
            "สคริปต์สร้างตารางสำหรับ Supabase (วางใน SQL Editor แล้วกด Run)",
            "สคริปต์สร้างฐานข้อมูลและตารางทั้งหมด (สำหรับรันใน SSMS เท่านั้น)")
        txtSqlScript.Clear()
    End Sub

    Private Sub cmbProvider_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProvider.SelectedIndexChanged
        UpdateProviderView()
    End Sub

    Private Sub rbWindowsAuth_CheckedChanged(sender As Object, e As EventArgs) Handles rbWindowsAuth.CheckedChanged
        UpdateAuthControls()
    End Sub

    Private Sub rbSqlAuth_CheckedChanged(sender As Object, e As EventArgs) Handles rbSqlAuth.CheckedChanged
        UpdateAuthControls()
    End Sub

    Private Sub UpdateAuthControls()
        Dim useSqlAuth As Boolean = rbSqlAuth.Checked
        txtUsername.Enabled = useSqlAuth
        txtPassword.Enabled = useSqlAuth

        If Not useSqlAuth Then
            txtUsername.Clear()
            txtPassword.Clear()
        End If
    End Sub

    Private Function BuildSettingsFromInputs() As DatabaseSettings
        Return New DatabaseSettings With {
            .Provider = If(IsSupabaseSelected(), DatabaseSettings.ProviderSupabase, DatabaseSettings.ProviderSqlServer),
            .Server = txtServer.Text.Trim(),
            .DatabaseName = txtDatabase.Text.Trim(),
            .UseWindowsAuth = rbWindowsAuth.Checked,
            .Username = If(rbSqlAuth.Checked, txtUsername.Text.Trim(), String.Empty),
            .ProtectedPasswordBase64 = If(rbSqlAuth.Checked AndAlso Not _loadedUseWindowsAuth,
                                          _loadedProtectedPasswordBase64,
                                          String.Empty),
            .SupabaseUrl = txtSupabaseUrl.Text.Trim(),
            .ProtectedSupabaseApiKeyBase64 = _loadedProtectedSupabaseKeyBase64
        }
    End Function

    Private Function ResolveSecretForAction() As String
        If IsSupabaseSelected() Then
            If Not String.IsNullOrWhiteSpace(txtSupabaseApiKey.Text) Then
                Return txtSupabaseApiKey.Text.Trim()
            End If
            If Not String.IsNullOrEmpty(_loadedProtectedSupabaseKeyBase64) Then
                Return DatabaseSettingsService.UnprotectPassword(_loadedProtectedSupabaseKeyBase64)
            End If
            Return String.Empty
        End If

        If rbWindowsAuth.Checked Then
            Return Nothing
        End If

        If Not String.IsNullOrEmpty(txtPassword.Text) Then
            Return txtPassword.Text
        End If

        If Not _loadedUseWindowsAuth AndAlso Not String.IsNullOrEmpty(_loadedProtectedPasswordBase64) Then
            Return DatabaseSettingsService.UnprotectPassword(_loadedProtectedPasswordBase64)
        End If

        Return String.Empty
    End Function

    Private Sub btnGenerateScript_Click(sender As Object, e As EventArgs) Handles btnGenerateScript.Click
        Try
            If IsSupabaseSelected() Then
                txtSqlScript.Text = DatabaseSettingsService.GenerateSupabaseSetupScript()
                lblTestStatus.ForeColor = Color.DarkGreen
                lblTestStatus.Text = "สร้างสคริปต์ PostgreSQL สำหรับ Supabase เรียบร้อยแล้ว"
            Else
                txtSqlScript.Text = DatabaseSettingsService.GenerateSetupScript(txtDatabase.Text)
                lblTestStatus.ForeColor = Color.DarkGreen
                lblTestStatus.Text = "สร้างสคริปต์ SQL เรียบร้อยแล้ว (สำหรับนำไปรันใน SSMS)"
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "ไม่สามารถสร้างสคริปต์ได้",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnCopyScript_Click(sender As Object, e As EventArgs) Handles btnCopyScript.Click
        If String.IsNullOrWhiteSpace(txtSqlScript.Text) Then
            MessageBox.Show("กรุณากด 'สร้างสคริปต์' ก่อนคัดลอก",
                            "ยังไม่มีสคริปต์",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
            Return
        End If

        Try
            Clipboard.SetText(txtSqlScript.Text)
            Dim targetApp As String = If(IsSupabaseSelected(), "Supabase SQL Editor", "SSMS")
            MessageBox.Show($"คัดลอกสคริปต์ SQL ไปยังคลิปบอร์ดแล้ว สามารถนำไปวางและรันใน {targetApp} ได้เลย",
                            "คัดลอกสำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("ไม่สามารถคัดลอกไปยังคลิปบอร์ดได้ กรุณาเลือกข้อความแล้วกด Ctrl+C",
                            "คัดลอกไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Async Sub btnTestConnection_Click(sender As Object, e As EventArgs) Handles btnTestConnection.Click
        btnTestConnection.Enabled = False
        btnSave.Enabled = False
        lblTestStatus.ForeColor = Color.DimGray
        lblTestStatus.Text = "กำลังทดสอบการเชื่อมต่อ..."

        Try
            Dim secret As String = ResolveSecretForAction()
            Dim result As (Success As Boolean, Message As String)

            If IsSupabaseSelected() Then
                result = Await SupabaseClient.TestConnectionAsync(txtSupabaseUrl.Text, secret)
            Else
                Dim settings As DatabaseSettings = BuildSettingsFromInputs()
                result = Await DatabaseSettingsService.TestConnectionAsync(settings, secret)
            End If

            lblTestStatus.ForeColor = If(result.Success, Color.DarkGreen, Color.Firebrick)
            lblTestStatus.Text = result.Message

        Catch ex As Exception
            lblTestStatus.ForeColor = Color.Firebrick
            lblTestStatus.Text = ex.Message
        Finally
            btnTestConnection.Enabled = True
            btnSave.Enabled = True
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim settings As DatabaseSettings = BuildSettingsFromInputs()
            Dim secret As String = ResolveSecretForAction()

            DatabaseSettingsService.SaveSettings(settings, secret)

            If IsSupabaseSelected() Then
                _loadedProtectedSupabaseKeyBase64 = DatabaseSettingsService.ProtectPassword(secret)
            Else
                _loadedUseWindowsAuth = settings.UseWindowsAuth
                _loadedProtectedPasswordBase64 = If(settings.UseWindowsAuth,
                                                    String.Empty,
                                                    DatabaseSettingsService.ProtectPassword(secret))
            End If

            MessageBox.Show("บันทึกการตั้งค่าฐานข้อมูลเรียบร้อยแล้ว โปรแกรมจะใช้ค่านี้ทันที",
                            "บันทึกสำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            DialogResult = DialogResult.OK
            Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message,
                            "บันทึกการตั้งค่าไม่สำเร็จ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

End Class
