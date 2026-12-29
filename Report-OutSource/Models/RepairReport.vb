Public Class RepairReport
    Public Property RepairReportId As Integer

    Public Property ReportDate As Date
    Public Property ReportTime As TimeSpan

    Public Property Department As String = String.Empty
    Public Property Machine As String = String.Empty
    Public Property Symptom As String = String.Empty
    Public Property DurationMinutes As Integer
    Public Property Resolution As String = String.Empty
    Public Property Status As String = "รับแจ้ง"
End Class