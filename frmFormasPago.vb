Public Class frmFormasPago
    Public Property modoSeleccion As Boolean = False
    Public Property filtroInicial As String = ""
    Public Property IdFormaPagoSeleccionada As String = ""
    Public Property NombreFormaPagoSeleccionada As String = ""

    Private tablaFormasPago As DataTable

    Private Sub frmFormasPago_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblAyuda.Visible = modoSeleccion
        llenarFormasPago()
        obtenerNuevoId()
        If modoSeleccion Then
            prepararBuscador(Me, Me.dgvFormasPago, Me.txtBuscarDescripcion, filtroInicial, Me.lblAyuda,
                             Me.pnlDatos, Me.btnAlta, Me.btnBaja, Me.btnModificar)
        End If
    End Sub

    Private Sub llenarFormasPago()
        tablaFormasPago = llenarTabla("spu_mostrar_forma_pago")
        mostrar(tablaFormasPago)
    End Sub

    Private Sub mostrar(ByVal datos As Object)
        Me.dgvFormasPago.DataSource = datos
        formatoColumnas(Me.dgvFormasPago, {"ID", "Descripción"}, {25, 75})
    End Sub

    Private Sub obtenerNuevoId()
        Me.txtIdFormaPago.Text = generarId("spu_generar_id_forma_de_pago", tablaFormasPago, "id_forma_pago").ToString()
    End Sub

    Private Sub limpiarCampos()
        Me.txtDescripcion.Clear()
        obtenerNuevoId()
        Me.txtDescripcion.Focus()
    End Sub

    Private Function datosValidos() As Boolean
        If Not esEntero(Me.txtIdFormaPago.Text) Or Me.txtDescripcion.Text.Trim = "" Then
            MsgBox("COMPLETÁ EL ID Y LA DESCRIPCIÓN DE LA FORMA DE PAGO", , "INFO")
            Return False
        End If
        Return True
    End Function

    Private Function leerFormaPago() As FormasDePago
        Dim fp As New FormasDePago
        fp.id_forma_pago = CInt(Me.txtIdFormaPago.Text)
        fp.descrip_forma_pago = Me.txtDescripcion.Text.Trim
        Return fp
    End Function

    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        If Not datosValidos() Then Exit Sub
        Dim fp As FormasDePago = leerFormaPago()

        If ejecutarSP("spu_alta_forma_de_pago", "@id_forma_pago", fp.id_forma_pago, "@descrip_forma_pago", fp.descrip_forma_pago) Then
            MsgBox("FORMA DE PAGO CREADA CON EXITO", , "INFO")
            llenarFormasPago()
            limpiarCampos()
        End If
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If Not datosValidos() Then Exit Sub
        Dim fp As FormasDePago = leerFormaPago()

        If ejecutarSP("spu_modificar_forma_de_pago", "@id_forma_pago", fp.id_forma_pago, "@descrip_forma_pago", fp.descrip_forma_pago) Then
            MsgBox("FORMA DE PAGO MODIFICADA CON EXITO", , "INFO")
            llenarFormasPago()
        End If
    End Sub

    Private Sub btnBaja_Click(sender As Object, e As EventArgs) Handles btnBaja.Click
        If Not esEntero(Me.txtIdFormaPago.Text) Then
            MsgBox("ELEGÍ UNA FORMA DE PAGO DE LA GRILLA", , "INFO")
            Exit Sub
        End If
        If MsgBox("SE DARA DE BAJA LA FORMA DE PAGO " & Me.txtDescripcion.Text & ". ¿CONTINUAR?", MsgBoxStyle.YesNo, "INFO") <> MsgBoxResult.Yes Then Exit Sub

        If ejecutarSP("spu_baja_forma_de_pago", "@id_forma_pago", CInt(Me.txtIdFormaPago.Text)) Then
            MsgBox("FORMA DE PAGO ELIMINADA CON EXITO", , "INFO")
            llenarFormasPago()
            limpiarCampos()
        End If
    End Sub

    Private Sub dgvFormasPago_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFormasPago.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim fila As DataGridViewRow = Me.dgvFormasPago.Rows(e.RowIndex)
        Me.txtIdFormaPago.Text = fila.Cells(0).Value.ToString()
        Me.txtDescripcion.Text = fila.Cells(1).Value.ToString()
    End Sub

    Private Sub seleccionar(ByVal fila As DataGridViewRow)
        If Not modoSeleccion Or fila Is Nothing Then Exit Sub
        IdFormaPagoSeleccionada = fila.Cells(0).Value.ToString()
        NombreFormaPagoSeleccionada = fila.Cells(1).Value.ToString()
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub dgvFormasPago_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFormasPago.CellDoubleClick
        If e.RowIndex >= 0 Then seleccionar(Me.dgvFormasPago.Rows(e.RowIndex))
    End Sub

    Private Sub elegirConEnter(sender As Object, e As KeyEventArgs) Handles dgvFormasPago.KeyDown, txtBuscarDescripcion.KeyDown
        If e.KeyCode = Keys.Enter AndAlso modoSeleccion Then
            e.SuppressKeyPress = True
            seleccionar(Me.dgvFormasPago.CurrentRow)
        End If
    End Sub

    Private Sub frmFormasPago_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If filtroInicial <> "" AndAlso Me.dgvFormasPago.Rows.Count = 1 Then seleccionar(Me.dgvFormasPago.Rows(0))
    End Sub

    Private Sub txtBuscarId_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarId.TextChanged
        If esEntero(Me.txtBuscarId.Text) Then
            mostrar(llenarTabla("spu_buscar_forma_pago", "@id_forma_pago", CInt(Me.txtBuscarId.Text)))
        Else
            mostrar(tablaFormasPago)
        End If
    End Sub

    Private Sub txtBuscarDescripcion_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarDescripcion.TextChanged
        mostrar(filtrar(tablaFormasPago, "descrip_forma_pago", Me.txtBuscarDescripcion.Text))
    End Sub

End Class
