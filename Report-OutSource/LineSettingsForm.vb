Public Class LineSettingsForm

    Private _loadedProtectedTokenBase64 As String = String.Empty

    Private Sub LineSettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSettingsPath.Text = "ไฟล์ตั้งค่า: " & LineSettingsService.SettingsFilePath

        Dim loadError As String = String.Empty
        Dim settings As LineSettings = LineSettingsService.TryLoadSettings(loadError)

        txtTargetId.Text = settings.TargetId
        _loadedProtectedTokenBase64 = settings.ProtectedChannelAccessTokenBase64

        If Not String.IsNullOrEmpty(loadError) Then
            lblTestStatus.ForeColor = Color.DarkOrange
            lblTestStatus.Text = loadError
        ElseIf Not LineSettingsService.HasSavedSettings() Then
            lblTestStatus.ForeColor = Color.DimGray
            lblTestStatus.Text = "ยังไม่ได้ตั้งค่า LINE OA"
        ElseIf Not String.IsNullOrEmpty(_loadedProtectedTokenBase64) Then
            lblTestStatus.ForeColor = Color.DimGray
            lblTestStatus.Text = "มี Token ที่บันทึกไว้แล้ว (เว้นว่างได้หากไม่ต้องการเปลี่ยน)"
        End If
    End Sub

    Private Function ResolveTokenForAction() As String
        If Not String.IsNullOrWhiteSpace(txtChannelAccessToken.Text) Then
            Return txtChannelAccessToken.Text.Trim()
        End If

        If Not String.IsNullOrEmpty(_loadedProtectedTokenBase64) Then
            Return LineSettingsService.UnprotectToken(_loadedProtectedTokenBase64)
        End If

        Return String.Empty
    End Function

    Private Async Sub btnTestSend_Click(sender As Object, e As EventArgs) Handles btnTestSend.Click
        btnTestSend.Enabled = False
        btnSave.Enabled = False
        lblTestStatus.ForeColor = Color.DimGray
        lblTestStatus.Text = "กำลังทดสอบส่งข้อความเข้า LINE..."

        Try
            Dim plainToken As String = ResolveTokenForAction()
            Dim result = Await LineMessagingService.SendTestMessageAsync(txtTargetId.Text, plainToken)

            lblTestStatus.ForeColor = If(result.Success, Color.DarkGreen, Color.Firebrick)
            lblTestStatus.Text = result.Message

        Catch ex As Exception
            lblTestStatus.ForeColor = Color.Firebrick
            lblTestStatus.Text = ex.Message
        Finally
            btnTestSend.Enabled = True
            btnSave.Enabled = True
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim plainToken As String = ResolveTokenForAction()
            LineSettingsService.SaveSettings(txtTargetId.Text, plainToken)
            _loadedProtectedTokenBase64 = LineSettingsService.ProtectToken(plainToken)

            MessageBox.Show("บันทึกการตั้งค่า LINE OA เรียบร้อยแล้ว",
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
