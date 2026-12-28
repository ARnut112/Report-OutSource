Public Class DatabaseSettings
    Public Property Provider As String = ProviderSqlServer
    Public Property Server As String = DefaultServer
    Public Property DatabaseName As String = DefaultDatabaseName
    Public Property UseWindowsAuth As Boolean = True
    Public Property Username As String = String.Empty
    Public Property ProtectedPasswordBase64 As String = String.Empty
    Public Property SupabaseUrl As String = String.Empty
    Public Property ProtectedSupabaseApiKeyBase64 As String = String.Empty

    Public Const ProviderSqlServer As String = "SqlServer"
    Public Const ProviderSupabase As String = "Supabase"
    Public Const DefaultServer As String = "localhost\SQLEXPRESS02"
    Public Const DefaultDatabaseName As String = "NightShiftRepairReport"
End Class
