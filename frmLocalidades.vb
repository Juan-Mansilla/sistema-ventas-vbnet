Public Class frmLocalidades
    Public Property modoSeleccion As Boolean = False
    Public Property CpSeleccionado As String = ""
    Public Property LocalidadSeleccionada As String = ""

    Private tablaLocalidades As DataTable

    Private Sub frmLocalidades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblAyuda.Visible = modoSeleccion
        llenarLocalidades()
    End Sub

    Private Sub llenarLocalidades()
        tablaLocalidades = llenarTabla("spu_mostrar_localidades")
        mostrar(tablaLocalidades)
    End Sub

    Private Sub mostrar(ByVal datos As Object)
        Me.dgvLocalidades.DataSource = datos
        formatoColumnas(Me.dgvLocalidades, {"C.P", "Localidad"}, {30, 70})
    End Sub

    Private Sub limpiarCampos()
        Me.txtCp.Clear()
        Me.txtLocalidad.Clear()
        Me.txtCp.Focus()
    End Sub

    Private Function datosValidos() As Boolean
        If Me.txtCp.Text.Trim = "" Or Me.txtLocalidad.Text.Trim = "" Then
            MsgBox("COMPLETÁ EL CÓDIGO POSTAL Y LA LOCALIDAD", , "INFO")
            Return False
        End If
        Return True
    End Function

    Private Function leerLocalidad() As Localidades
        Dim loc As New Localidades
        loc.cp = Me.txtCp.Text.Trim
        loc.localidad = Me.txtLocalidad.Text.Trim
        Return loc
    End Function

    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        If Not datosValidos() Then Exit Sub
        Dim loc As Localidades = leerLocalidad()

        If ejecutarSP("spu_alta_localidad", "@cp", loc.cp, "@localidad", loc.localidad) Then
            MsgBox("LOCALIDAD CREADA CON EXITO", , "INFO")
            llenarLocalidades()
            limpiarCampos()
        End If
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If Not datosValidos() Then Exit Sub
        Dim loc As Localidades = leerLocalidad()

        If ejecutarSP("spu_modificar_localidad", "@cp", loc.cp, "@localidad", loc.localidad) Then
            MsgBox("LOCALIDAD MODIFICADA CON EXITO", , "INFO")
            llenarLocalidades()
        End If
    End Sub

    Private Sub btnBaja_Click(sender As Object, e As EventArgs) Handles btnBaja.Click
        Dim cp As String = Me.txtCp.Text.Trim
        If cp = "" Then
            MsgBox("ELEGÍ UNA LOCALIDAD DE LA GRILLA", , "INFO")
            Exit Sub
        End If
        If MsgBox("SE DARA DE BAJA LA LOCALIDAD " & cp & ". ¿CONTINUAR?", MsgBoxStyle.YesNo, "INFO") <> MsgBoxResult.Yes Then Exit Sub

        If ejecutarSP("spu_baja_localidad", "@cp", cp) Then
            MsgBox("LOCALIDAD ELIMINADA CON EXITO", , "INFO")
            llenarLocalidades()
            limpiarCampos()
        End If
    End Sub

    Private Sub dgvLocalidades_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLocalidades.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim fila As DataGridViewRow = Me.dgvLocalidades.Rows(e.RowIndex)
        Me.txtCp.Text = fila.Cells(0).Value.ToString()
        Me.txtLocalidad.Text = fila.Cells(1).Value.ToString()
    End Sub

    Private Sub seleccionar(ByVal fila As DataGridViewRow)
        If Not modoSeleccion Or fila Is Nothing Then Exit Sub
        CpSeleccionado = fila.Cells(0).Value.ToString()
        LocalidadSeleccionada = fila.Cells(1).Value.ToString()
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub dgvLocalidades_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLocalidades.CellDoubleClick
        If e.RowIndex >= 0 Then seleccionar(Me.dgvLocalidades.Rows(e.RowIndex))
    End Sub

    Private Sub dgvLocalidades_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvLocalidades.KeyDown
        If e.KeyCode = Keys.Enter AndAlso modoSeleccion Then
            e.SuppressKeyPress = True
            seleccionar(Me.dgvLocalidades.CurrentRow)
        End If
    End Sub

    Private Sub txtBuscarCp_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarCp.TextChanged
        Dim vista As New DataView(tablaLocalidades)
        vista.RowFilter = "cp LIKE '" & textoParaLike(Me.txtBuscarCp.Text) & "%'"
        mostrar(vista)
    End Sub

    Private Sub txtBuscarCp_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarCp.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True
        Dim cp As String = Me.txtBuscarCp.Text.Trim
        If cp = "" Then Exit Sub

        Dim dt As DataTable = llenarTabla("spu_buscar_localidad_X_cp", "@cp", cp)
        If dt.Rows.Count = 0 Then
            MsgBox("NO EXISTE UNA LOCALIDAD CON EL C.P. " & cp, , "INFO")
            Me.txtBuscarCp.SelectAll()
            Exit Sub
        End If

        mostrar(dt)
        Me.txtCp.Text = dt.Rows(0)("cp").ToString()
        Me.txtLocalidad.Text = dt.Rows(0)("localidad").ToString()
        seleccionar(Me.dgvLocalidades.Rows(0))
    End Sub

    Private Sub txtBuscarLocalidad_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarLocalidad.TextChanged
        mostrar(llenarTabla("spu_buscar_localidad_X_localidad", "@localidad", Me.txtBuscarLocalidad.Text.Trim))
    End Sub

End Class
