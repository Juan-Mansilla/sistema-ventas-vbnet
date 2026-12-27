Public Class frmClientes
    Public Property modoSeleccion As Boolean = False
    Public Property filtroInicial As String = ""
    Public Property IdClienteSeleccionado As String = ""
    Public Property NombreClienteSeleccionado As String = ""

    Private tablaClientes As DataTable

    Private Sub frmClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblAyuda.Visible = modoSeleccion
        llenarClientes()
        obtenerNuevoId()
        If modoSeleccion Then
            prepararBuscador(Me, Me.dgvClientes, Me.txtBuscarRazonSocial, filtroInicial, Me.lblAyuda,
                             Me.pnlDatos, Me.btnAlta, Me.btnBaja, Me.btnModificar)
        End If
    End Sub

    Private Sub llenarClientes()
        tablaClientes = llenarTabla("spu_mostrar_clientes")
        mostrar(tablaClientes)
    End Sub

    Private Sub mostrar(ByVal datos As Object)
        Me.dgvClientes.DataSource = datos
        formatoColumnas(Me.dgvClientes, {"ID", "Razón Social", "C.P", "Localidad", "Mail", "Teléfono"}, {10, 28, 10, 16, 22, 14})
        Me.dgvClientes.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Private Sub obtenerNuevoId()
        Me.txtIdCliente.Text = generarId("spu_generar_id_cliente", tablaClientes, "id_cliente").ToString()
    End Sub

    Private Sub limpiarCampos()
        Me.txtRazonSocial.Clear()
        Me.txtCp.Clear()
        Me.lblNombreLocalidad.Text = "--"
        Me.txtMail.Clear()
        Me.txtTelefono.Clear()
        obtenerNuevoId()
        Me.txtRazonSocial.Focus()
    End Sub

    Private Function valorOpcional(ByVal texto As String) As Object
        If texto.Trim = "" Then Return DBNull.Value
        Return texto.Trim
    End Function

    Private Function datosValidos() As Boolean
        If Not esEntero(Me.txtIdCliente.Text) Then
            MsgBox("EL ID DEL CLIENTE DEBE SER UN NÚMERO ENTERO", , "INFO")
            Return False
        End If
        If Me.txtRazonSocial.Text.Trim = "" Or Me.txtCp.Text.Trim = "" Then
            MsgBox("COMPLETÁ LA RAZÓN SOCIAL Y EL CÓDIGO POSTAL", , "INFO")
            Return False
        End If
        Return True
    End Function

    Private Function leerCliente() As Clientes
        Dim cli As New Clientes
        cli.id_cliente = CInt(Me.txtIdCliente.Text)
        cli.razon_social = Me.txtRazonSocial.Text.Trim
        cli.cp = Me.txtCp.Text.Trim
        cli.mail = Me.txtMail.Text
        cli.telefono = Me.txtTelefono.Text
        Return cli
    End Function

    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        If Not datosValidos() Then Exit Sub
        Dim cli As Clientes = leerCliente()

        If ejecutarSP("spu_alta_clientes", "@id_cliente", cli.id_cliente, "@razon_social", cli.razon_social, "@cp", cli.cp,
                      "@mail", valorOpcional(cli.mail), "@telefono", valorOpcional(cli.telefono)) Then
            MsgBox("CLIENTE CREADO CON EXITO", , "INFO")
            llenarClientes()
            limpiarCampos()
        End If
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If Not datosValidos() Then Exit Sub
        Dim cli As Clientes = leerCliente()

        If ejecutarSP("spu_modificar_clientes", "@id_cliente", cli.id_cliente, "@razon_social", cli.razon_social, "@cp", cli.cp,
                      "@mail", valorOpcional(cli.mail), "@telefono", valorOpcional(cli.telefono)) Then
            MsgBox("CLIENTE MODIFICADO CON EXITO", , "INFO")
            llenarClientes()
        End If
    End Sub

    Private Sub btnBaja_Click(sender As Object, e As EventArgs) Handles btnBaja.Click
        If Not esEntero(Me.txtIdCliente.Text) Then Exit Sub
        If MsgBox("SE DARA DE BAJA EL CLIENTE " & Me.txtRazonSocial.Text & ". ¿CONTINUAR?", MsgBoxStyle.YesNo, "INFO") <> MsgBoxResult.Yes Then Exit Sub

        If ejecutarSP("spu_baja_clientes", "@id_cliente", CInt(Me.txtIdCliente.Text)) Then
            MsgBox("CLIENTE ELIMINADO CON EXITO", , "INFO")
            llenarClientes()
            limpiarCampos()
        End If
    End Sub

    Private Sub dgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim fila As DataGridViewRow = Me.dgvClientes.Rows(e.RowIndex)
        Me.txtIdCliente.Text = fila.Cells(0).Value.ToString()
        Me.txtRazonSocial.Text = fila.Cells(1).Value.ToString()
        Me.txtCp.Text = fila.Cells(2).Value.ToString()
        Me.lblNombreLocalidad.Text = fila.Cells(3).Value.ToString()
        Me.txtMail.Text = fila.Cells(4).Value.ToString()
        Me.txtTelefono.Text = fila.Cells(5).Value.ToString()
    End Sub

    Private Sub txtCp_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCp.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim frmLoc As New frmLocalidades()
        frmLoc.modoSeleccion = True
        If frmLoc.ShowDialog() = DialogResult.OK Then
            Me.txtCp.Text = frmLoc.CpSeleccionado
            Me.lblNombreLocalidad.Text = frmLoc.LocalidadSeleccionada
        End If
    End Sub

    Private Sub seleccionar(ByVal fila As DataGridViewRow)
        If Not modoSeleccion Or fila Is Nothing Then Exit Sub
        IdClienteSeleccionado = fila.Cells(0).Value.ToString()
        NombreClienteSeleccionado = fila.Cells(1).Value.ToString()
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub dgvClientes_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellDoubleClick
        If e.RowIndex >= 0 Then seleccionar(Me.dgvClientes.Rows(e.RowIndex))
    End Sub

    Private Sub elegirConEnter(sender As Object, e As KeyEventArgs) Handles dgvClientes.KeyDown, txtBuscarRazonSocial.KeyDown
        If e.KeyCode = Keys.Enter AndAlso modoSeleccion Then
            e.SuppressKeyPress = True
            seleccionar(Me.dgvClientes.CurrentRow)
        End If
    End Sub

    Private Sub frmClientes_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If filtroInicial <> "" AndAlso Me.dgvClientes.Rows.Count = 1 Then seleccionar(Me.dgvClientes.Rows(0))
    End Sub

    Private Sub txtBuscarId_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarId.TextChanged
        If esEntero(Me.txtBuscarId.Text) Then
            mostrar(llenarTabla("spu_buscar_cliente_X_venta", "@id_cliente", CInt(Me.txtBuscarId.Text)))
        Else
            mostrar(tablaClientes)
        End If
    End Sub

    Private Sub txtBuscarRazonSocial_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarRazonSocial.TextChanged
        mostrar(filtrar(tablaClientes, "razon_social", Me.txtBuscarRazonSocial.Text))
    End Sub

    Private Sub txtCp_TextChanged(sender As Object, e As EventArgs) Handles txtCp.TextChanged

    End Sub
End Class
