Public Class frmMain

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblFecha.Text = Date.Now.ToString("dd/MM/yyyy")
        Me.lblUsuario.Text = "Usuario: " & wusuario
    End Sub

    Private Sub btnNavVentas_Click(sender As Object, e As EventArgs) Handles btnNavVentas.Click
        VentasToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavClientes_Click(sender As Object, e As EventArgs) Handles btnNavClientes.Click
        ClientesToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavProductos_Click(sender As Object, e As EventArgs) Handles btnNavProductos.Click
        ProductosToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavRubros_Click(sender As Object, e As EventArgs) Handles btnNavRubros.Click
        RubrosToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavLocalidades_Click(sender As Object, e As EventArgs) Handles btnNavLocalidades.Click
        LocalidadesToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavFormasPago_Click(sender As Object, e As EventArgs) Handles btnNavFormasPago.Click
        FormasDePagoToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavRepPrecios_Click(sender As Object, e As EventArgs) Handles btnNavRepPrecios.Click
        ReporteListaPreciosToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavRepFecha_Click(sender As Object, e As EventArgs) Handles btnNavRepFecha.Click
        ReporteVentasFechaToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavRepRubro_Click(sender As Object, e As EventArgs) Handles btnNavRepRubro.Click
        ReporteVentasRubroToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnNavBackup_Click(sender As Object, e As EventArgs) Handles btnNavBackup.Click
        BackupToolStripMenuItem.PerformClick()
    End Sub

    Private Sub LocalidadesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LocalidadesToolStripMenuItem.Click
        Dim frm As New frmLocalidades
        frm.ShowDialog()
    End Sub

    Private Sub ClientesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientesToolStripMenuItem.Click
        Dim frm As New frmClientes
        frm.ShowDialog()
    End Sub

    Private Sub RubrosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RubrosToolStripMenuItem.Click
        Dim frm As New frmRubros
        frm.ShowDialog()
    End Sub

    Private Sub ProductosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProductosToolStripMenuItem.Click
        Dim frm As New frmProductos
        frm.ShowDialog()
    End Sub

    Private Sub FormasDePagoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FormasDePagoToolStripMenuItem.Click
        Dim frm As New frmFormasPago
        frm.ShowDialog()
    End Sub

    Private Sub VentasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VentasToolStripMenuItem.Click
        Dim frm As New frmVentas
        frm.ShowDialog()
    End Sub

    Private Sub ReporteListaPreciosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReporteListaPreciosToolStripMenuItem.Click
        Dim frm As New frmImprimirListaPrecios
        frm.ShowDialog()
    End Sub

    Private Sub ReporteVentasFechaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReporteVentasFechaToolStripMenuItem.Click
        Dim frm As New frmImprimirVentasFecha
        frm.ShowDialog()
    End Sub

    Private Sub ReporteVentasRubroToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReporteVentasRubroToolStripMenuItem.Click
        Dim frm As New frmImprimirVentasRubro
        frm.ShowDialog()
    End Sub

    Private Sub BackupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackupToolStripMenuItem.Click
        Dim ruta As String = wruta_backup

        If MsgBox("¿Desea generar el backup de la base de datos?" & vbCrLf & vbCrLf & ruta,
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "BACKUP") <> MsgBoxResult.Yes Then
            Exit Sub
        End If

        If conexion.conexion.State <> ConnectionState.Open Then
            conectar()
        End If

        Dim cmdBackup As New SqlClient.SqlCommand("spu_backup_full", conexion.conexion)
        cmdBackup.CommandType = CommandType.StoredProcedure
        cmdBackup.CommandTimeout = 0
        cmdBackup.Parameters.AddWithValue("@ruta", ruta)

        Try
            Me.Cursor = Cursors.WaitCursor
            cmdBackup.ExecuteNonQuery()
            MsgBox("BACKUP GENERADO CON ÉXITO EN:" & vbCrLf & vbCrLf & ruta, MsgBoxStyle.Information, "INFO")
        Catch ex As Exception
            Debug.WriteLine(ex.ToString())
            MsgBox("No se pudo generar el backup.", MsgBoxStyle.Critical, "Error")
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub CerrarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CerrarToolStripMenuItem.Click
        Me.Close()
    End Sub
End Class
