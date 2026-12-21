Imports Microsoft.Data.SqlClient

Public NotInheritable Class DbConnection
    Private Sub New()
    End Sub

    Private Const ConnectionString As String =
        "Server=localhost\SQLEXPRESS02;Database=NightShiftRepairReport;Integrated Security=True;TrustServerCertificate=True;"

    Public Shared Function CreateConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function
End Class