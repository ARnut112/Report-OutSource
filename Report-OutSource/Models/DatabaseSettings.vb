Public Class DatabaseSettings
    Public Property Server As String = DefaultServer
    Public Property DatabaseName As String = DefaultDatabaseName
    Public Property UseWindowsAuth As Boolean = True
    Public Property Username As String = String.Empty
    Public Property ProtectedPasswordBase64 As String = String.Empty

    Public Const DefaultServer As String = "localhost\SQLEXPRESS02"
    Public Const DefaultDatabaseName As String = "NightShiftRepairReport"
End Class

