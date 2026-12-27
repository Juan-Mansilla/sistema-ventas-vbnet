Public Class frmImprimirListaPrecios

    Private Sub frmImprimirListaPrecios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mostrarReporte(Me.ReportViewer1, llenarTabla("spu_reporte_lista_precios"))
    End Sub

End Class
