Imports System.Globalization

Public Class AutoSendRule
    Public Property Id As String = Guid.NewGuid().ToString("N")
    Public Property DaysOfWeek As List(Of Integer) = New List(Of Integer)()
    Public Property SendTime As String = "07:00"
    Public Property ReportDayOffset As Integer = 0

    Private Shared ReadOnly OrderedDays As (DayNum As Integer, ShortThai As String)() = {
        (1, "จ."),
        (2, "อ."),
        (3, "พ."),
        (4, "พฤ."),
        (5, "ศ."),
        (6, "ส."),
        (0, "อา.")
    }

    Public Function MatchesDate(targetDate As Date) As Boolean
        If DaysOfWeek Is Nothing OrElse DaysOfWeek.Count = 0 Then
            Return False
        End If
        Return DaysOfWeek.Contains(CInt(targetDate.DayOfWeek))
    End Function

    Public Function TryGetSendTime(ByRef result As TimeSpan) As Boolean
        Return TimeSpan.TryParseExact(
            If(SendTime, String.Empty).Trim(),
            "hh\:mm",
            CultureInfo.InvariantCulture,
            result)
    End Function

    Public Function GetDaysDisplayText() As String
        If DaysOfWeek Is Nothing OrElse DaysOfWeek.Count = 0 Then
            Return "ไม่ได้เลือกวัน"
        End If

        Dim names As New List(Of String)()
        For Each entry In OrderedDays
            If DaysOfWeek.Contains(entry.DayNum) Then
                names.Add(entry.ShortThai)
            End If
        Next

        If names.Count = 7 Then
            Return "ทุกวัน"
        End If

        Return String.Join(" ", names)
    End Function

    Public Overrides Function ToString() As String
        Dim targetText As String = If(ReportDayOffset = -1, "รายงานของเมื่อวาน", "รายงานของวันนี้")
        Return $"[{GetDaysDisplayText()}] {SendTime} น. • {targetText}"
    End Function
End Class

