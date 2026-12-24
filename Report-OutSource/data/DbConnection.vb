Imports Microsoft.Data.SqlClient

Public NotInheritable Class DbConnection
    Private Shared ReadOnly CacheLock As New Object()
    Private Shared _cachedConnectionString As String = Nothing

    Private Sub New()
    End Sub

    Public Shared Sub InvalidateCache()
        SyncLock CacheLock
            _cachedConnectionString = Nothing
        End SyncLock
    End Sub

    Public Shared Function CreateConnection() As SqlConnection
        Dim connectionString As String
        SyncLock CacheLock
            If String.IsNullOrEmpty(_cachedConnectionString) Then
                _cachedConnectionString = DatabaseSettingsService.BuildActiveConnectionString()
            End If
            connectionString = _cachedConnectionString
        End SyncLock

        Return New SqlConnection(connectionString)
    End Function
End Class