Imports Microsoft.Reporting.WinForms

Public Class frmImprimirVentasFecha

    Private Sub frmImprimirVentasFecha_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.dtpDesde.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        Me.dtpHasta.Value = Date.Today
        generarReporte()
    End Sub

    Private Sub btnGenerar_Click(sender As Object, e As EventArgs) Handles btnGenerar.Click
        generarReporte()
    End Sub

    Private Sub generarReporte()
        Dim desde As Date = Me.dtpDesde.Value.Date
        Dim hasta As Date = Me.dtpHasta.Value.Date
        If desde > hasta Then
            MsgBox("LA FECHA DESDE NO PUEDE SER MAYOR QUE LA FECHA HASTA", , "INFO")
            Exit Sub
        End If

        Me.ReportViewer1.LocalReport.SetParameters(
            New ReportParameter("PERIODO", "Desde el " & desde.ToString("dd/MM/yyyy") & " hasta el " & hasta.ToString("dd/MM/yyyy")))
        mostrarReporte(Me.ReportViewer1, llenarTabla("spu_reporte_ventas_por_fecha", "@desde", desde, "@hasta", hasta))
    End Sub

End Class
