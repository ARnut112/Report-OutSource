Imports Microsoft.Data.SqlClient

Public NotInheritable Class DbConnection
    Private Sub New()
    End Sub

    Public Shared Function CreateConnection() As SqlConnection
        Dim connectionString As String = DatabaseSettingsService.BuildActiveConnectionString()
        Return New SqlConnection(connectionString)
    End Function
End Class