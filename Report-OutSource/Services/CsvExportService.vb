Imports ClosedXML.Excel
Imports System.Globalization
Imports System.Collections.Generic

Public Class CsvExportService

    Public Sub ExportDailyReport(
        filePath As String,
        reports As IEnumerable(Of RepairReport))

        Try
            Using workbook As New XLWorkbook()
                Dim sheet = workbook.Worksheets.Add("รายงานแจ้งซ่อม")

                ' หัวรายงานรวมเซลล์ B2:H2
                Dim titleRange = sheet.Range("B2:H2")
                titleRange.Merge()
                sheet.Cell("B2").Value = "รายงานแจ้งซ่อม"
                titleRange.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center
                titleRange.Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center
                titleRange.Style.Fill.BackgroundColor = XLColor.LightBlue
                titleRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                sheet.Row(2).Height = 24

                ' หัวคอลัมน์
                Dim headers As String() = {
                    "วันที่", "เวลา", "แผนก", "เครื่อง",
                    "อาการ", "เวลาที่ใช้", "วิธีแก้ไข"
                }

                For columnIndex As Integer = 0 To headers.Length - 1
                    sheet.Cell(3, columnIndex + 2).Value = headers(columnIndex)
                Next

                Dim headerRange = sheet.Range("B3:H3")
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue
                headerRange.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center
                headerRange.Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin
                headerRange.Style.Alignment.WrapText = True
                sheet.Row(3).Height = 24

                ' ข้อมูลเริ่มแถว 4
                Dim row As Integer = 4

                If reports IsNot Nothing Then
                    For Each report As RepairReport In reports
                        sheet.Cell(row, 2).Value =
                            report.ReportDate.ToString(
                                "d-MMM",
                                CultureInfo.GetCultureInfo("th-TH"))

                        sheet.Cell(row, 3).Value =
                            report.ReportTime.ToString("hh\:mm")

                        sheet.Cell(row, 4).Value = report.Department
                        sheet.Cell(row, 5).Value = report.Machine
                        sheet.Cell(row, 6).Value = report.Symptom
                        sheet.Cell(row, 7).Value =
                            report.DurationMinutes.ToString() & " นาที"
                        sheet.Cell(row, 8).Value = report.Resolution

                        row += 1
                    Next
                End If

                ' สร้างพื้นที่ตารางอย่างน้อย 10 แถวว่าง
                Dim lastRow As Integer = Math.Max(row - 1, 13)
                Dim tableRange = sheet.Range($"B4:H{lastRow}")

                tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin
                tableRange.Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center
                tableRange.Style.Alignment.WrapText = True

                ' กำหนดความกว้างคอลัมน์ก่อนจัดความสูงแถว
                sheet.Column("A").Width = 3
                sheet.Column("B").Width = 12
                sheet.Column("C").Width = 12
                sheet.Column("D").Width = 14
                sheet.Column("E").Width = 12
                sheet.Column("F").Width = 48
                sheet.Column("G").Width = 12
                sheet.Column("H").Width = 32

                ' ให้แถวที่มีข้อมูลสูงพอสำหรับข้อความที่ตัดหลายบรรทัด
                For rowIndex As Integer = 4 To row - 1
                    sheet.Row(rowIndex).Height = 42
                Next

                ' กำหนดความสูงแถวว่างท้ายตาราง
                For rowIndex As Integer = row To lastRow
                    sheet.Row(rowIndex).Height = 22
                Next

                ' ตั้งค่าหน้ากระดาษ
                sheet.SheetView.FreezeRows(3)
                sheet.PageSetup.PagesWide = 1
                sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape
                sheet.PageSetup.Margins.Top = 0.4
                sheet.PageSetup.Margins.Bottom = 0.4

                workbook.SaveAs(filePath)
            End Using

        Catch ex As Exception
            Throw New ApplicationException(
        "รายละเอียดข้อผิดพลาด:" & Environment.NewLine & ex.ToString(),
        ex)
        End Try
    End Sub

End Class