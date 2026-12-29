Imports ClosedXML.Excel
Imports System.Globalization
Imports System.Collections.Generic
Imports System.IO

Public Class CsvExportService

    Public Sub ExportDailyReport(
        filePath As String,
        reports As IEnumerable(Of RepairReport))

        If String.IsNullOrWhiteSpace(filePath) Then
            Throw New ArgumentException("กรุณาระบุตำแหน่งไฟล์ที่ต้องการบันทึก", NameOf(filePath))
        End If

        Try
            Using workbook As New XLWorkbook()
                Dim sheet = workbook.Worksheets.Add("รายงานแจ้งซ่อม")

                ' หัวรายงานรวมเซลล์ B2:I2
                Dim titleRange = sheet.Range("B2:I2")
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
                    "อาการ", "เวลาที่ใช้", "วิธีแก้ไข", "สถานะ"
                }

                For columnIndex As Integer = 0 To headers.Length - 1
                    sheet.Cell(3, columnIndex + 2).Value = headers(columnIndex)
                Next

                Dim headerRange = sheet.Range("B3:I3")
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
                        If report Is Nothing Then Continue For

                        sheet.Cell(row, 2).Value =
                            report.ReportDate.ToString(
                                "d-MMM",
                                CultureInfo.GetCultureInfo("th-TH"))

                        sheet.Cell(row, 3).Value =
                            report.ReportTime.ToString("hh\:mm")

                        sheet.Cell(row, 4).Value = If(report.Department, String.Empty)
                        sheet.Cell(row, 5).Value = If(report.Machine, String.Empty)
                        sheet.Cell(row, 6).Value = If(report.Symptom, String.Empty)
                        sheet.Cell(row, 7).Value =
                            report.DurationMinutes.ToString() & " นาที"
                        sheet.Cell(row, 8).Value = If(report.Resolution, String.Empty)
                        sheet.Cell(row, 9).Value = If(String.IsNullOrWhiteSpace(report.Status), "รับแจ้ง", report.Status)

                        row += 1
                    Next
                End If

                ' สร้างพื้นที่ตารางอย่างน้อย 10 แถวว่าง
                Dim lastRow As Integer = Math.Max(row - 1, 13)
                Dim tableRange = sheet.Range($"B4:I{lastRow}")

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
                sheet.Column("I").Width = 16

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

        Catch ex As IOException
            Throw New ApplicationException(
                "ไม่สามารถบันทึกไฟล์ได้ กรุณาปิดไฟล์ Excel ที่เปิดอยู่แล้วลองใหม่อีกครั้ง",
                ex)
        Catch ex As Exception
            Throw New ApplicationException(
        "ส่งออกไฟล์ Excel ไม่สำเร็จ กรุณาลองใหม่อีกครั้ง",
        ex)
        End Try
    End Sub

End Class