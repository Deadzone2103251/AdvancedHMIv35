Imports System.Linq
Imports DocumentFormat.OpenXml
Imports DocumentFormat.OpenXml.Packaging
Imports DocumentFormat.OpenXml.Spreadsheet

Module ExcelWriter

    Public Sub WriteToExcel(filePath As String, values As List(Of String))

        ' Si no existe, crear archivo
        If Not IO.File.Exists(filePath) Then
            CreateExcel(filePath)
        End If

        ' Abrir documento
        Using document As SpreadsheetDocument = SpreadsheetDocument.Open(filePath, True)
            Dim workbookPart = document.WorkbookPart
            Dim sheet = workbookPart.Workbook.Sheets.GetFirstChild(Of Sheet)()
            Dim worksheetPart = CType(workbookPart.GetPartById(sheet.Id), WorksheetPart)
            Dim sheetData = worksheetPart.Worksheet.GetFirstChild(Of SheetData)()

            ' Crear nueva fila
            Dim newRow As New Row()

            Dim columnIndex As Integer = 0
            For Each value In values
                columnIndex += 1
                Dim cell As New Cell()
                cell.CellReference = GetColumnName(columnIndex) & (sheetData.Elements(Of Row)().Count() + 1)
                cell.DataType = CellValues.String
                cell.CellValue = New CellValue(value)
                newRow.Append(cell)
            Next

            sheetData.Append(newRow)
            worksheetPart.Worksheet.Save()
        End Using

    End Sub


    Private Sub CreateExcel(path As String)
        Using document As SpreadsheetDocument = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook)
            Dim workbookPart = document.AddWorkbookPart()
            workbookPart.Workbook = New Workbook()

            Dim worksheetPart = workbookPart.AddNewPart(Of WorksheetPart)()
            worksheetPart.Worksheet = New Worksheet(New SheetData())

            Dim sheets = document.WorkbookPart.Workbook.AppendChild(New Sheets())
            Dim sheet = New Sheet() With {
            .Id = document.WorkbookPart.GetIdOfPart(worksheetPart),
            .SheetId = 1,
            .Name = "Datos"
        }
            sheets.Append(sheet)
        End Using
    End Sub

    Private Function GetColumnName(columnIndex As Integer) As String
        Dim dividend = columnIndex
        Dim columnName = ""

        While dividend > 0
            Dim modulo = (dividend - 1) Mod 26
            columnName = Chr(65 + modulo) & columnName
            dividend = CInt((dividend - modulo) / 26)
        End While

        Return columnName
    End Function

End Module


