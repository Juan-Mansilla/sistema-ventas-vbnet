Imports Microsoft.Reporting.WinForms

Public Class frmImprimirVentasRubro

    Private Sub txtIdRubro_KeyDown(sender As Object, e As KeyEventArgs) Handles txtIdRubro.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim frmRub As New frmRubros()
        frmRub.modoSeleccion = True
        If frmRub.ShowDialog() = DialogResult.OK Then
            Me.txtIdRubro.Text = frmRub.IdRubroSeleccionado
            Me.lblNombreRubro.Text = frmRub.NombreRubroSeleccionado
            generarReporte()
        End If
    End Sub

    Private Sub btnGenerar_Click(sender As Object, e As EventArgs) Handles btnGenerar.Click
        generarReporte()
    End Sub

    Private Sub generarReporte()
        If Not esEntero(Me.txtIdRubro.Text) Or Me.lblNombreRubro.Text = "--" Then
            MsgBox("ELEGÍ UN RUBRO (ENTER EN EL CAMPO RUBRO)", , "INFO")
            Exit Sub
        End If

        Me.ReportViewer1.LocalReport.SetParameters(New ReportParameter("RUBRO", "Rubro: " & Me.lblNombreRubro.Text))
        mostrarReporte(Me.ReportViewer1, llenarTabla("spu_reporte_ventas_por_rubro", "@id_rubro", CInt(Me.txtIdRubro.Text)))
    End Sub

End Class
