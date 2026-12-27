Public Class frmImprimirComprobante

    Private Sub frmImprimirComprobante_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblTituloForm.Text = "Comprobante de Venta N° " & wid_venta
        mostrarReporte(Me.ReportViewer1, llenarTabla("spu_imprimir_comprobante", "@id_venta", wid_venta))
    End Sub

End Class
