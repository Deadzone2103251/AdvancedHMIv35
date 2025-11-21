Imports System.ComponentModel

Public Class MainForm
    '*******************************************************************************
    '* Stop polling when the form is not visible in order to reduce communications
    '*******************************************************************************
    Private NotFirstShow As Boolean

    Private Sub Form_VisibleChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.VisibleChanged
        If NotFirstShow Then
            AdvancedHMIDrivers.Utilities.StopComsOnHidden(components, Me)
        Else
            NotFirstShow = True
        End If
    End Sub
    Private TablaEventos As New DataTable

    '***************************************************************
    '* Ensure forms are disposed correctly
    '***************************************************************
    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim index As Integer
        While index < My.Application.OpenForms.Count
            If My.Application.OpenForms(index) Is Me Then
                index += 1
            Else
                My.Application.OpenForms(index).Close()
            End If
        End While
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Crear columnas de la tabla
        dgvEventos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        TablaEventos.Columns.Add("Fecha/Hora")
        TablaEventos.Columns.Add("Equipo")
        TablaEventos.Columns.Add("Dirección")
        TablaEventos.Columns.Add("Valor")
        TablaEventos.Columns.Add("Estado")

        'Enlazar DataGridView
        dgvEventos.DataSource = TablaEventos

    End Sub

    ' Variables de estado previo
    Private PrevLed10 As Integer = -99
    Private PrevLed1 As Integer = -99
    Private PrevLed2 As Integer = -99
    Private PrevLed3 As Integer = -99
    Private PrevLed4 As Integer = -99

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            ' Leer directamente del PLC
            Dim eq10 As Integer = ModbusTCPCom1.Read("4001")
            Dim eq1 As Integer = ModbusTCPCom1.Read("4002")
            Dim eq2 As Integer = ModbusTCPCom1.Read("4003")
            Dim eq3 As Integer = ModbusTCPCom1.Read("4004")
            Dim eq4 As Integer = ModbusTCPCom1.Read("4005")

            ' Registrar cambios con dirección incluida
            CheckAndLog("Equipo 0", PrevLed10, eq10, "4001")
            CheckAndLog("Equipo 1", PrevLed1, eq1, "4002")
            CheckAndLog("Equipo 2", PrevLed2, eq2, "4003")
            CheckAndLog("Equipo 3", PrevLed3, eq3, "4004")
            CheckAndLog("Equipo 4", PrevLed4, eq4, "4005")

            ' Actualizar valores previos
            PrevLed10 = eq10
            PrevLed1 = eq1
            PrevLed2 = eq2
            PrevLed3 = eq3
            PrevLed4 = eq4

        Catch ex As Exception
            ' Manejar lectura fallida → registrar estado -1
            CheckAndLog("ERROR DE LECTURA - Falla de comunicación", 0, -1, "N/A")
        End Try
    End Sub

    Private Sub CheckAndLog(nombre As String, valorPrevio As Integer, valorActual As Integer, direccion As String)
        Dim carpeta As String = "C:\Users\SE0054\Documents\AdvancedHMI\Logs\"
        If Not System.IO.Directory.Exists(carpeta) Then
            System.IO.Directory.CreateDirectory(carpeta)
        End If

        If valorPrevio <> -1 AndAlso valorPrevio <> valorActual Then

            Dim estado As String = If(valorActual = 1, "Verde (En servicio)",
                               If(valorActual = 0, "Rojo (Fuera de servicio)", "Falla de comunicación"))

            Dim fecha As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            Dim linea As String = $"{fecha} - {nombre} (Dirección {direccion}) cambió a {valorActual} - {estado}"

            'Registrar en TXT
            Dim rutaTxt As String = carpeta & "eventos_log.txt"
            System.IO.File.AppendAllText(rutaTxt, linea & Environment.NewLine)

            'Registrar en Excel
            WriteToExcel(carpeta & "eventos_log.xlsx",
                         New List(Of String) From {linea})

            '🔥 NUEVO → Agregar a la tabla para el DataGridView
            TablaEventos.Rows.Add(fecha, nombre, direccion, valorActual, estado)

            'Mantener scroll abajo
            dgvEventos.FirstDisplayedScrollingRowIndex = dgvEventos.RowCount - 1

        End If
    End Sub

    Private Sub AlignedLabel1_Click(sender As Object, e As EventArgs) Handles AlignedLabel1.Click

    End Sub

    Private Sub ModbusTCPCom1_DataReceived(sender As Object, e As Drivers.Common.PlcComEventArgs) Handles ModbusTCPCom1.DataReceived

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub
End Class
