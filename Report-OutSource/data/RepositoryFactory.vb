Public NotInheritable Class RepositoryFactory

    Private Sub New()
    End Sub

    Public Shared Function IsSupabaseActive() As Boolean
        Dim loadError As String = String.Empty
        Dim settings As DatabaseSettings = DatabaseSettingsService.TryLoadSettings(loadError)
        Return String.Equals(settings.Provider, DatabaseSettings.ProviderSupabase, StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function CreateRepairReportRepository() As IRepairReportRepository
        If IsSupabaseActive() Then
            Return New SupabaseRepairReportRepository()
        End If
        Return New RepairReportRepository()
    End Function

    Public Shared Function CreateMasterDataRepository() As IMasterDataRepository
        If IsSupabaseActive() Then
            Return New SupabaseMasterDataRepository()
        End If
        Return New MasterDataRepository()
    End Function

End Class

