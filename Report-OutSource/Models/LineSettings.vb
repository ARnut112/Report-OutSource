Public Class LineSettings
    Public Property TargetId As String = String.Empty
    Public Property ProtectedChannelAccessTokenBase64 As String = String.Empty
    Public Property AutoSendEnabled As Boolean = False
    Public Property AutoSendTime As String = "07:00"
    Public Property AutoSendReportDayOffset As Integer = 0
    Public Property LastAutoSentDate As String = String.Empty
    Public Property AutoSendRules As List(Of AutoSendRule) = New List(Of AutoSendRule)()
    Public Property LastAutoSentRuleKeys As List(Of String) = New List(Of String)()
    Public Property ExcelExportFolder As String = String.Empty
    Public Property CloudFolderUrl As String = String.Empty
End Class
