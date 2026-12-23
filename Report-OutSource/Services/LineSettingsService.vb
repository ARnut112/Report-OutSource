Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions

Public Class LineSettingsService

    Private Shared ReadOnly DpapiEntropy As Byte() =
        Encoding.UTF8.GetBytes("Report-OutSource.LineSettings.v1")

    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {
        .WriteIndented = True
    }

    Private Shared ReadOnly TargetIdPattern As New Regex(
        "^[UCR][0-9a-fA-F]{16,64}$",
        RegexOptions.Compiled)

    Public Shared ReadOnly Property SettingsFilePath As String
        Get
            Dim appDataDir As String = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData)
            Return Path.Combine(appDataDir, "Report-OutSource", "line-settings.json")
        End Get
    End Property

    Public Shared Function HasSavedSettings() As Boolean
        Return File.Exists(SettingsFilePath)
    End Function

    Public Shared Function LoadSettings() As LineSettings
        Dim path As String = SettingsFilePath
        If Not File.Exists(path) Then
            Return New LineSettings()
        End If

        Try
            Dim json As String = File.ReadAllText(path, Encoding.UTF8)
            Dim loaded As LineSettings = JsonSerializer.Deserialize(Of LineSettings)(json, JsonOptions)
            If loaded Is Nothing Then
                Return New LineSettings()
            End If

            loaded.TargetId = If(loaded.TargetId, String.Empty).Trim()
            loaded.ProtectedChannelAccessTokenBase64 = If(loaded.ProtectedChannelAccessTokenBase64, String.Empty)
            Return loaded

        Catch ex As Exception
            Throw New ApplicationException(
                "ไม่สามารถอ่านไฟล์ตั้งค่า LINE ได้ กรุณาตั้งค่าใหม่อีกครั้ง", ex)
        End Try
    End Function

    Public Shared Function TryLoadSettings(ByRef errorMessage As String) As LineSettings
        errorMessage = String.Empty
        Try
            Return LoadSettings()
        Catch ex As Exception
            errorMessage = ex.Message
            Return New LineSettings()
        End Try
    End Function

    Public Shared Sub ValidateTargetId(targetId As String)
        Dim clean As String = If(targetId, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(clean) Then
            Throw New ArgumentException("กรุณากรอก User ID (U...) หรือ Group ID (C...)")
        End If

        If Not TargetIdPattern.IsMatch(clean) Then
            Throw New ArgumentException("รูปแบบ Target ID ไม่ถูกต้อง (ต้องขึ้นต้นด้วย U, C หรือ R และตามด้วยตัวอักษร/ตัวเลข)")
        End If
    End Sub

    Public Shared Sub SaveSettings(targetId As String, plainToken As String)
        Dim cleanTarget As String = If(targetId, String.Empty).Trim()
        ValidateTargetId(cleanTarget)

        If String.IsNullOrWhiteSpace(plainToken) Then
            Throw New ArgumentException("กรุณากรอก Channel Access Token")
        End If

        Dim toSave As New LineSettings With {
            .TargetId = cleanTarget,
            .ProtectedChannelAccessTokenBase64 = ProtectToken(plainToken.Trim())
        }

        Dim targetPath As String = SettingsFilePath
        Dim targetDir As String = Path.GetDirectoryName(targetPath)
        If Not String.IsNullOrEmpty(targetDir) AndAlso Not Directory.Exists(targetDir) Then
            Directory.CreateDirectory(targetDir)
        End If

        Dim tempPath As String = targetPath & ".tmp"
        Dim json As String = JsonSerializer.Serialize(toSave, JsonOptions)
        File.WriteAllText(tempPath, json, Encoding.UTF8)
        File.Move(tempPath, targetPath, overwrite:=True)
    End Sub

    Public Shared Function ProtectToken(plainToken As String) As String
        If String.IsNullOrWhiteSpace(plainToken) Then
            Return String.Empty
        End If

        Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainToken)
        Dim protectedBytes As Byte() = ProtectedData.Protect(
            plainBytes,
            DpapiEntropy,
            DataProtectionScope.CurrentUser)

        Array.Clear(plainBytes, 0, plainBytes.Length)
        Return Convert.ToBase64String(protectedBytes)
    End Function

    Public Shared Function UnprotectToken(protectedTokenBase64 As String) As String
        If String.IsNullOrWhiteSpace(protectedTokenBase64) Then
            Return String.Empty
        End If

        Try
            Dim protectedBytes As Byte() = Convert.FromBase64String(protectedTokenBase64)
            Dim plainBytes As Byte() = ProtectedData.Unprotect(
                protectedBytes,
                DpapiEntropy,
                DataProtectionScope.CurrentUser)

            Try
                Return Encoding.UTF8.GetString(plainBytes)
            Finally
                Array.Clear(plainBytes, 0, plainBytes.Length)
            End Try

        Catch ex As CryptographicException
            Throw New ApplicationException(
                "ไม่สามารถถอดรหัส Channel Access Token ที่บันทึกไว้ได้ (อาจถูกสร้างจากบัญชีผู้ใช้หรือเครื่องอื่น) กรุณากรอก Token ใหม่", ex)
        Catch ex As FormatException
            Throw New ApplicationException(
                "ข้อมูล Token ที่บันทึกไว้เสียหาย กรุณากรอก Token และบันทึกใหม่", ex)
        End Try
    End Function

End Class
