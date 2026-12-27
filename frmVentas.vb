Public Class frmVentas

    Private Const ID_CLIENTE_DEFECTO As Integer = 1
    Private Const ID_FORMA_PAGO_DEFECTO As Integer = 1

    Private tablaVentas As DataTable
    Private tablaDetalle As DataTable
    Private ventaGuardada As Boolean = False
    Private itemDesdeGrilla As Boolean = False

    Private Sub frmVentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.dtpDesde.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        Me.dtpHasta.Value = Date.Today
        llenarVentas()
        nuevaVenta()
    End Sub

    Private Sub frmVentas_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.txtIdProducto.Focus()
    End Sub

    Private Sub frmVentas_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        descartarVentaVacia()
    End Sub

    Private Sub nuevaVenta()
        descartarVentaVacia()
        ventaGuardada = False
        Me.txtIdVenta.Text = generarId("spu_generar_id_venta", tablaVentas, "id_venta").ToString()
        Me.txtFecha.Text = Date.Now.ToString("dd/MM/yyyy HH:mm")
        Me.txtUsuario.Text = wusuario
        Me.txtIdCliente.Text = ID_CLIENTE_DEFECTO.ToString()
        Me.txtCliente.Text = nombreCliente(Me.txtIdCliente.Text)
        Me.txtIdFormaPago.Text = ID_FORMA_PAGO_DEFECTO.ToString()
        Me.txtFormaPago.Text = nombreFormaPago(Me.txtIdFormaPago.Text)
        limpiarItem()
        tablaDetalle = Nothing
        Me.dgvDetalle.DataSource = Nothing
        Me.lblTotal.Text = "$ 0,00"
        actualizarBotones()
        Me.txtIdProducto.Focus()
    End Sub

    Private Sub descartarVentaVacia()
        If Not ventaGuardada Then Exit Sub
        If tablaDetalle IsNot Nothing AndAlso tablaDetalle.Rows.Count > 0 Then Exit Sub
        If ejecutarSP("spu_baja_ventas", "@id_venta", CInt(Me.txtIdVenta.Text)) Then
            ventaGuardada = False
            llenarVentas()
        End If
    End Sub

    Private Sub actualizarBotones()
        Me.btnBaja.Enabled = ventaGuardada
        Me.btnImprimir.Enabled = ventaGuardada
    End Sub

    Private Function cabeceraValida() As Boolean
        If Not esEntero(Me.txtIdCliente.Text) Or Me.txtCliente.Text = "" Then
            MsgBox("ELEGÍ UN CLIENTE (ESCRIBÍ EL N° Y ENTER, O ENTER PARA BUSCAR)", , "INFO")
            Me.txtIdCliente.Focus()
            Return False
        End If
        If Not esEntero(Me.txtIdFormaPago.Text) Or Me.txtFormaPago.Text = "" Then
            MsgBox("ELEGÍ UNA FORMA DE PAGO (ESCRIBÍ EL N° Y ENTER, O ENTER PARA BUSCAR)", , "INFO")
            Me.txtIdFormaPago.Focus()
            Return False
        End If
        Return True
    End Function

    Private Function totalVenta() As Decimal
        If tablaDetalle Is Nothing OrElse tablaDetalle.Rows.Count = 0 Then Return 0
        Return CDec(tablaDetalle.Compute("SUM(precio_r)", ""))
    End Function

    Private Function asegurarCabecera() As Boolean
        If Not cabeceraValida() Then Return False
        If ventaGuardada Then Return True

        Me.txtIdVenta.Text = generarId("spu_generar_id_venta", tablaVentas, "id_venta").ToString()

        Dim venta As New Ventas
        venta.id_venta = CInt(Me.txtIdVenta.Text)
        venta.id_forma_pago = CInt(Me.txtIdFormaPago.Text)
        venta.id_cliente = CInt(Me.txtIdCliente.Text)
        venta.id_usuario = wid_usuario
        venta.total = 0
        If Not ejecutarSP("spu_alta_ventas", "@id_venta", venta.id_venta, "@id_forma_pago", venta.id_forma_pago,
                          "@id_cliente", venta.id_cliente, "@id_usuario", venta.id_usuario, "@total", venta.total) Then Return False

        ventaGuardada = True
        Me.txtFecha.Text = Date.Now.ToString("dd/MM/yyyy HH:mm")
        actualizarBotones()
        Return True
    End Function

    Private Function grabarCabecera() As Boolean
        If Not cabeceraValida() Then Return False
        Return ejecutarSP("spu_modificar_ventas", "@id_venta", CInt(Me.txtIdVenta.Text),
                          "@id_forma_pago", CInt(Me.txtIdFormaPago.Text), "@id_cliente", CInt(Me.txtIdCliente.Text),
                          "@total", totalVenta())
    End Function

    Private Sub cabeceraCambiada()
        If ventaGuardada AndAlso grabarCabecera() Then llenarVentas()
    End Sub

    Private Sub btnNueva_Click(sender As Object, e As EventArgs) Handles btnNueva.Click
        nuevaVenta()
    End Sub

    Private Sub btnBaja_Click(sender As Object, e As EventArgs) Handles btnBaja.Click
        If MsgBox("SE ANULARÁ LA VENTA N° " & Me.txtIdVenta.Text & " Y SE DEVOLVERÁ EL STOCK. ¿CONTINUAR?",
                  MsgBoxStyle.YesNo, "INFO") <> MsgBoxResult.Yes Then Exit Sub

        If ejecutarSP("spu_baja_ventas", "@id_venta", CInt(Me.txtIdVenta.Text)) Then
            ventaGuardada = False
            llenarVentas()
            nuevaVenta()
        End If
    End Sub

    Private Sub btnImprimir_Click(sender As Object, e As EventArgs) Handles btnImprimir.Click
        If tablaDetalle Is Nothing OrElse tablaDetalle.Rows.Count = 0 Then
            MsgBox("LA VENTA NO TIENE PRODUCTOS PARA IMPRIMIR", , "INFO")
            Exit Sub
        End If
        wid_venta = CInt(Me.txtIdVenta.Text)
        Dim frm As New frmImprimirComprobante()
        frm.ShowDialog()
    End Sub

    Private Sub txtIdCliente_KeyDown(sender As Object, e As KeyEventArgs) Handles txtIdCliente.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim nombre As String = nombreCliente(Me.txtIdCliente.Text)
        If nombre <> "" Then
            Me.txtCliente.Text = nombre
        ElseIf Not elegirCliente() Then
            Exit Sub
        End If

        cabeceraCambiada()
        Me.txtIdProducto.Focus()
    End Sub

    Private Sub txtIdCliente_TextChanged(sender As Object, e As EventArgs) Handles txtIdCliente.TextChanged
        Me.txtCliente.Clear()
    End Sub

    Private Function nombreCliente(ByVal id As String) As String
        If Not esEntero(id) Then Return ""
        Dim dt As DataTable = llenarTabla("spu_buscar_cliente_X_venta", "@id_cliente", CInt(id))
        If dt.Rows.Count = 0 Then Return ""
        Return dt.Rows(0)("razon_social").ToString()
    End Function

    Private Function elegirCliente() As Boolean
        Dim frmCli As New frmClientes()
        frmCli.modoSeleccion = True
        If Not esEntero(Me.txtIdCliente.Text) Then frmCli.filtroInicial = Me.txtIdCliente.Text.Trim
        If frmCli.ShowDialog() <> DialogResult.OK Then Return False

        Me.txtIdCliente.Text = frmCli.IdClienteSeleccionado
        Me.txtCliente.Text = frmCli.NombreClienteSeleccionado
        Return True
    End Function

    Private Sub txtIdFormaPago_KeyDown(sender As Object, e As KeyEventArgs) Handles txtIdFormaPago.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim nombre As String = nombreFormaPago(Me.txtIdFormaPago.Text)
        If nombre <> "" Then
            Me.txtFormaPago.Text = nombre
        ElseIf Not elegirFormaPago() Then
            Exit Sub
        End If

        cabeceraCambiada()
        Me.txtIdProducto.Focus()
    End Sub

    Private Sub txtIdFormaPago_TextChanged(sender As Object, e As EventArgs) Handles txtIdFormaPago.TextChanged
        Me.txtFormaPago.Clear()
    End Sub

    Private Function nombreFormaPago(ByVal id As String) As String
        If Not esEntero(id) Then Return ""
        Dim dt As DataTable = llenarTabla("spu_buscar_forma_pago", "@id_forma_pago", CInt(id))
        If dt.Rows.Count = 0 Then Return ""
        Return dt.Rows(0)("descrip_forma_pago").ToString()
    End Function

    Private Function elegirFormaPago() As Boolean
        Dim frmFp As New frmFormasPago()
        frmFp.modoSeleccion = True
        If Not esEntero(Me.txtIdFormaPago.Text) Then frmFp.filtroInicial = Me.txtIdFormaPago.Text.Trim
        If frmFp.ShowDialog() <> DialogResult.OK Then Return False

        Me.txtIdFormaPago.Text = frmFp.IdFormaPagoSeleccionada
        Me.txtFormaPago.Text = frmFp.NombreFormaPagoSeleccionada
        Return True
    End Function

    Private Sub llenarDetalle()
        tablaDetalle = llenarTabla("spu_mostrar_detalle_venta", "@id_venta", CInt(Me.txtIdVenta.Text))
        Me.dgvDetalle.DataSource = tablaDetalle
        formatoColumnas(Me.dgvDetalle, {"Venta", "Fila", "ID Prod.", "Descripción", "Precio", "Cant.", "Subtotal"}, {10, 8, 10, 40, 14, 9, 16})
        Me.dgvDetalle.Columns(0).Visible = False
        For Each i As Integer In {1, 2, 5}
            Me.dgvDetalle.Columns(i).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next
        For Each i As Integer In {4, 6}
            Me.dgvDetalle.Columns(i).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            Me.dgvDetalle.Columns(i).DefaultCellStyle.Format = "N2"
        Next
        Me.lblTotal.Text = "$ " & totalVenta().ToString("N2")
    End Sub

    Private Sub actualizarTotal()
        llenarDetalle()
        grabarCabecera()
        llenarVentas()
        limpiarItem()
        Me.txtIdProducto.Focus()
    End Sub

    Private Sub limpiarItem()
        Me.txtIdProducto.Clear()
        Me.txtProducto.Clear()
        Me.txtPrecio.Clear()
        Me.txtCantidad.Clear()
        Me.lblStock.Text = "Stock: --"
        itemDesdeGrilla = False
        Me.btnAgregar.Text = "AGREGAR"
    End Sub

    Private Function buscarProducto(ByVal idProducto As Integer) As DataRow
        Dim dt As DataTable = llenarTabla("spu_buscar_producto_X_detalle_venta", "@id_producto", idProducto)
        If dt.Rows.Count = 0 Then Return Nothing
        Return dt.Rows(0)
    End Function

    Private Function stockActual(ByVal idProducto As Integer) As Integer
        Dim prod As DataRow = buscarProducto(idProducto)
        Return If(prod Is Nothing, 0, CInt(prod("stock")))
    End Function

    Private Function renglonDelProducto(ByVal idProducto As Integer) As DataRow
        If tablaDetalle Is Nothing Then Return Nothing
        Return tablaDetalle.Select("id_producto = " & idProducto).FirstOrDefault()
    End Function

    Private Function itemValido() As Boolean
        If Not esEntero(Me.txtIdProducto.Text) Or Me.txtProducto.Text = "" Then
            MsgBox("ELEGÍ UN PRODUCTO (ESCRIBÍ EL CÓDIGO O EL NOMBRE Y ENTER)", , "INFO")
            Me.txtIdProducto.Focus()
            Return False
        End If
        If Not esEntero(Me.txtCantidad.Text) OrElse CInt(Me.txtCantidad.Text) <= 0 Then
            MsgBox("LA CANTIDAD DEBE SER MAYOR A CERO", , "INFO")
            Me.txtCantidad.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If Not itemValido() Then Exit Sub

        Dim det As New DetalleVenta
        det.id_venta = CInt(Me.txtIdVenta.Text)
        det.id_producto = CInt(Me.txtIdProducto.Text)
        det.precio = CDec(Me.txtPrecio.Text)
        det.cantidad = CInt(Me.txtCantidad.Text)

        Dim renglon As DataRow = renglonDelProducto(det.id_producto)
        Dim cantidadAnterior As Integer = If(renglon Is Nothing, 0, CInt(renglon("cantidad")))
        If renglon IsNot Nothing AndAlso Not itemDesdeGrilla Then det.cantidad += cantidadAnterior

        Dim stock As Integer = stockActual(det.id_producto)
        If det.cantidad - cantidadAnterior > stock Then
            MsgBox("STOCK INSUFICIENTE. DISPONIBLE: " & stock, MsgBoxStyle.Exclamation, "INFO")
            Me.txtCantidad.Focus()
            Me.txtCantidad.SelectAll()
            Exit Sub
        End If
        If Not asegurarCabecera() Then Exit Sub

        Dim ok As Boolean
        If renglon Is Nothing Then
            det.id_fila = generarId("spu_generar_id_fila", tablaDetalle, "id_fila", "@id_venta", det.id_venta)
            ok = ejecutarSP("spu_alta_detalle_venta", "@id_venta", det.id_venta, "@id_producto", det.id_producto,
                            "@id_fila", det.id_fila, "@precio", det.precio, "@cantidad", det.cantidad)
        Else
            ok = ejecutarSP("spu_modificar_detalle_venta", "@id_venta", det.id_venta, "@id_producto", det.id_producto,
                            "@precio", det.precio, "@cantidad", det.cantidad)
        End If
        If ok Then actualizarTotal()
    End Sub

    Private Sub btnQuitar_Click(sender As Object, e As EventArgs) Handles btnQuitar.Click
        quitarRenglon()
    End Sub

    Private Sub quitarRenglon()
        If Not esEntero(Me.txtIdProducto.Text) AndAlso Me.dgvDetalle.CurrentRow IsNot Nothing Then
            cargarItemDesdeGrilla(Me.dgvDetalle.CurrentRow)
        End If
        If Not esEntero(Me.txtIdProducto.Text) OrElse renglonDelProducto(CInt(Me.txtIdProducto.Text)) Is Nothing Then
            MsgBox("ELEGÍ EN LA GRILLA EL PRODUCTO QUE QUERÉS QUITAR", , "INFO")
            Exit Sub
        End If
        If Not cabeceraValida() Then Exit Sub
        If MsgBox("SE QUITARÁ " & Me.txtProducto.Text & " DE LA VENTA. ¿CONTINUAR?", MsgBoxStyle.YesNo, "INFO") <> MsgBoxResult.Yes Then Exit Sub

        If ejecutarSP("spu_baja_detalle_venta", "@id_venta", CInt(Me.txtIdVenta.Text), "@id_producto", CInt(Me.txtIdProducto.Text)) Then
            actualizarTotal()
        End If
    End Sub

    Private Sub txtIdProducto_KeyDown(sender As Object, e As KeyEventArgs) Handles txtIdProducto.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim prod As DataRow = Nothing
        If esEntero(Me.txtIdProducto.Text) Then prod = buscarProducto(CInt(Me.txtIdProducto.Text))

        If prod IsNot Nothing Then
            mostrarProducto(prod("id_producto").ToString(), prod("descripcion").ToString(), CDec(prod("precio")), CInt(prod("stock")))
        Else
            elegirProducto()
        End If
    End Sub

    Private Sub elegirProducto()
        Dim frmProd As New frmProductos()
        frmProd.modoSeleccion = True
        If Not esEntero(Me.txtIdProducto.Text) Then frmProd.filtroInicial = Me.txtIdProducto.Text.Trim
        If frmProd.ShowDialog() <> DialogResult.OK Then Exit Sub

        mostrarProducto(frmProd.IdProductoSeleccionado, frmProd.DescripcionSeleccionada,
                        frmProd.PrecioSeleccionado, frmProd.StockSeleccionado)
    End Sub

    Private Sub mostrarProducto(ByVal id As String, ByVal descripcion As String, ByVal precio As Decimal, ByVal stock As Integer)
        Me.txtIdProducto.Text = id
        Me.txtProducto.Text = descripcion
        Me.txtPrecio.Text = precio.ToString("0.00")
        Me.lblStock.Text = "Stock: " & stock
        Me.txtCantidad.Text = "1"
        itemDesdeGrilla = False
        Me.btnAgregar.Text = "AGREGAR"
        Me.txtCantidad.Focus()
        Me.txtCantidad.SelectAll()
    End Sub

    Private Sub txtIdProducto_TextChanged(sender As Object, e As EventArgs) Handles txtIdProducto.TextChanged
        Me.txtProducto.Clear()
        Me.txtPrecio.Clear()
        Me.txtCantidad.Clear()
        Me.lblStock.Text = "Stock: --"
        itemDesdeGrilla = False
        Me.btnAgregar.Text = "AGREGAR"
    End Sub

    Private Sub txtCantidad_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCantidad.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnAgregar.PerformClick()
        End If
    End Sub

    Private Sub dgvDetalle_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDetalle.CellClick
        If e.RowIndex < 0 Then Exit Sub
        cargarItemDesdeGrilla(Me.dgvDetalle.Rows(e.RowIndex))
        Me.txtCantidad.Focus()
        Me.txtCantidad.SelectAll()
    End Sub

    Private Sub cargarItemDesdeGrilla(ByVal fila As DataGridViewRow)
        Me.txtIdProducto.Text = fila.Cells("id_producto").Value.ToString()
        Me.txtProducto.Text = fila.Cells("descripcion").Value.ToString()
        Me.txtPrecio.Text = CDec(fila.Cells("precio").Value).ToString("0.00")
        Me.txtCantidad.Text = fila.Cells("cantidad").Value.ToString()
        Me.lblStock.Text = "Stock: " & stockActual(CInt(Me.txtIdProducto.Text))
        itemDesdeGrilla = True
        Me.btnAgregar.Text = "ACTUALIZAR"
    End Sub

    Private Sub dgvDetalle_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvDetalle.KeyDown
        If e.KeyCode = Keys.Delete AndAlso Me.dgvDetalle.CurrentRow IsNot Nothing Then
            e.SuppressKeyPress = True
            cargarItemDesdeGrilla(Me.dgvDetalle.CurrentRow)
            quitarRenglon()
        End If
    End Sub

    Private Sub llenarVentas()
        tablaVentas = llenarTabla("spu_mostrar_ventas")
        mostrarVentas(tablaVentas)
    End Sub

    Private Sub mostrarVentas(ByVal datos As DataTable)
        Me.dgvVentas.DataSource = datos
        For Each col As DataGridViewColumn In Me.dgvVentas.Columns
            Select Case col.Name
                Case "id_venta"
                    col.HeaderText = "N°"
                    col.FillWeight = 14
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                Case "fecha"
                    col.HeaderText = "Fecha"
                    col.FillWeight = 24
                    col.DefaultCellStyle.Format = "dd/MM/yyyy"
                Case "razon_social"
                    col.HeaderText = "Cliente"
                    col.FillWeight = 38
                Case "total"
                    col.HeaderText = "Total"
                    col.FillWeight = 24
                    col.DefaultCellStyle.Format = "N2"
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                Case Else
                    col.Visible = False
            End Select
        Next
    End Sub

    Private Sub dgvVentas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvVentas.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim idVenta As Integer = CInt(Me.dgvVentas.Rows(e.RowIndex).Cells("id_venta").Value)
        descartarVentaVacia()

        Dim v As DataRow = tablaVentas.Select("id_venta = " & idVenta).FirstOrDefault()
        If v Is Nothing Then Exit Sub

        Me.txtIdVenta.Text = v("id_venta").ToString()
        Me.txtFecha.Text = CDate(v("fecha")).ToString("dd/MM/yyyy HH:mm")
        Me.txtUsuario.Text = v("usuario").ToString()
        Me.txtIdCliente.Text = v("id_cliente").ToString()
        Me.txtCliente.Text = v("razon_social").ToString()
        Me.txtIdFormaPago.Text = v("id_forma_pago").ToString()
        Me.txtFormaPago.Text = v("descrip_forma_pago").ToString()

        ventaGuardada = True
        limpiarItem()
        llenarDetalle()
        actualizarBotones()
    End Sub

    Private Sub btnBuscarFecha_Click(sender As Object, e As EventArgs) Handles btnBuscarFecha.Click
        If Me.dtpDesde.Value.Date > Me.dtpHasta.Value.Date Then
            MsgBox("LA FECHA DESDE NO PUEDE SER MAYOR QUE LA FECHA HASTA", , "INFO")
            Exit Sub
        End If
        mostrarVentas(llenarTabla("spu_buscar_ventas_X_fecha", "@desde", Me.dtpDesde.Value.Date, "@hasta", Me.dtpHasta.Value.Date))
    End Sub

    Private Sub btnVerTodas_Click(sender As Object, e As EventArgs) Handles btnVerTodas.Click
        Me.txtBuscarRubro.Clear()
        Me.lblNombreRubroBuscar.Text = "--"
        llenarVentas()
    End Sub

    Private Sub txtBuscarRubro_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarRubro.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim frmRub As New frmRubros()
        frmRub.modoSeleccion = True
        If frmRub.ShowDialog() <> DialogResult.OK Then Exit Sub
        Me.txtBuscarRubro.Text = frmRub.IdRubroSeleccionado
        Me.lblNombreRubroBuscar.Text = frmRub.NombreRubroSeleccionado
        mostrarVentas(llenarTabla("spu_buscar_ventas_X_rubro", "@id_rubro", CInt(Me.txtBuscarRubro.Text)))
    End Sub

    Private Sub txtIdVenta_TextChanged(sender As Object, e As EventArgs) Handles txtIdVenta.TextChanged

    End Sub

    Private Sub lblTotal_Click(sender As Object, e As EventArgs) Handles lblTotal.Click

    End Sub

End Class
