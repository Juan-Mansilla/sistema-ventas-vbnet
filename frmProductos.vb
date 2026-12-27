Public Class frmProductos
    Public Property modoSeleccion As Boolean = False
    Public Property filtroInicial As String = ""
    Public Property IdProductoSeleccionado As String = ""
    Public Property DescripcionSeleccionada As String = ""
    Public Property PrecioSeleccionado As Decimal = 0
    Public Property StockSeleccionado As Integer = 0

    Private tablaProductos As DataTable

    Private Sub frmProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblAyuda.Visible = modoSeleccion
        llenarProductos()
        obtenerNuevoId()
        If modoSeleccion Then
            prepararBuscador(Me, Me.dgvProductos, Me.txtBuscarDescripcion, filtroInicial, Me.lblAyuda,
                             Me.pnlDatos, Me.btnAlta, Me.btnBaja, Me.btnModificar)
        End If
    End Sub

    Private Sub llenarProductos()
        tablaProductos = llenarTabla("spu_mostrar_productos")
        mostrar(tablaProductos)
    End Sub

    Private Sub mostrar(ByVal datos As Object)
        Me.dgvProductos.DataSource = datos
        formatoColumnas(Me.dgvProductos, {"ID", "Descripción", "Precio", "Stock", "ID Rubro", "Rubro"}, {10, 40, 15, 10, 10, 20})
        Me.dgvProductos.Columns(4).Visible = False
        Me.dgvProductos.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.dgvProductos.Columns(2).DefaultCellStyle.Format = "N2"
        Me.dgvProductos.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Private Sub obtenerNuevoId()
        Me.txtIdProducto.Text = generarId("spu_generar_id_producto", tablaProductos, "id_producto").ToString()
    End Sub

    Private Sub limpiarCampos()
        Me.txtDescripcion.Clear()
        Me.txtPrecio.Clear()
        Me.txtStock.Clear()
        Me.txtIdRubro.Clear()
        Me.lblNombreRubro.Text = "--"
        obtenerNuevoId()
        Me.txtDescripcion.Focus()
    End Sub

    Private Function datosValidos() As Boolean
        If Not esEntero(Me.txtIdProducto.Text) Then
            MsgBox("EL ID DEL PRODUCTO DEBE SER UN NÚMERO ENTERO", , "INFO")
            Return False
        End If
        If Me.txtDescripcion.Text.Trim = "" Then
            MsgBox("COMPLETÁ LA DESCRIPCIÓN DEL PRODUCTO", , "INFO")
            Return False
        End If
        Dim precio As Decimal
        If Not Decimal.TryParse(Me.txtPrecio.Text, precio) OrElse precio < 0 OrElse precio > 99999999 Then
            MsgBox("EL PRECIO DEBE SER UN NÚMERO ENTRE 0 Y 99.999.999", , "INFO")
            Return False
        End If
        If Not esEntero(Me.txtStock.Text) OrElse CInt(Me.txtStock.Text) < 0 Then
            MsgBox("EL STOCK DEBE SER UN NÚMERO MAYOR O IGUAL A CERO", , "INFO")
            Return False
        End If
        If Not esEntero(Me.txtIdRubro.Text) Then
            MsgBox("ELEGÍ UN RUBRO (ENTER EN EL CAMPO RUBRO)", , "INFO")
            Return False
        End If
        Return True
    End Function

    Private Function leerProducto() As Productos
        Dim prod As New Productos
        prod.id_producto = CInt(Me.txtIdProducto.Text)
        prod.descripcion = Me.txtDescripcion.Text.Trim
        prod.precio = CDec(Me.txtPrecio.Text)
        prod.stock = CInt(Me.txtStock.Text)
        prod.id_rubro = CInt(Me.txtIdRubro.Text)
        Return prod
    End Function

    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        If Not datosValidos() Then Exit Sub
        Dim prod As Productos = leerProducto()

        If ejecutarSP("spu_alta_producto", "@id_producto", prod.id_producto, "@descripcion", prod.descripcion,
                      "@precio", prod.precio, "@stock", prod.stock, "@id_rubro", prod.id_rubro) Then
            MsgBox("PRODUCTO CREADO CON EXITO", , "INFO")
            llenarProductos()
            limpiarCampos()
        End If
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If Not datosValidos() Then Exit Sub
        Dim prod As Productos = leerProducto()

        If ejecutarSP("spu_modificar_producto", "@id_producto", prod.id_producto, "@descripcion", prod.descripcion,
                      "@precio", prod.precio, "@stock", prod.stock, "@id_rubro", prod.id_rubro) Then
            MsgBox("PRODUCTO MODIFICADO CON EXITO", , "INFO")
            llenarProductos()
        End If
    End Sub

    Private Sub btnBaja_Click(sender As Object, e As EventArgs) Handles btnBaja.Click
        If Not esEntero(Me.txtIdProducto.Text) Then Exit Sub
        If MsgBox("SE DARA DE BAJA EL PRODUCTO " & Me.txtDescripcion.Text & ". ¿CONTINUAR?", MsgBoxStyle.YesNo, "INFO") <> MsgBoxResult.Yes Then Exit Sub

        If ejecutarSP("spu_baja_producto", "@id_producto", CInt(Me.txtIdProducto.Text)) Then
            MsgBox("PRODUCTO ELIMINADO CON EXITO", , "INFO")
            llenarProductos()
            limpiarCampos()
        End If
    End Sub

    Private Sub dgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductos.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim fila As DataGridViewRow = Me.dgvProductos.Rows(e.RowIndex)
        Me.txtIdProducto.Text = fila.Cells(0).Value.ToString()
        Me.txtDescripcion.Text = fila.Cells(1).Value.ToString()
        Me.txtPrecio.Text = CDec(fila.Cells(2).Value).ToString("0.00")
        Me.txtStock.Text = fila.Cells(3).Value.ToString()
        Me.txtIdRubro.Text = fila.Cells(4).Value.ToString()
        Me.lblNombreRubro.Text = fila.Cells(5).Value.ToString()
    End Sub

    Private Sub txtIdRubro_KeyDown(sender As Object, e As KeyEventArgs) Handles txtIdRubro.KeyDown
        If e.KeyCode <> Keys.Enter Then Exit Sub
        e.SuppressKeyPress = True

        Dim frmRub As New frmRubros()
        frmRub.modoSeleccion = True
        If frmRub.ShowDialog() = DialogResult.OK Then
            Me.txtIdRubro.Text = frmRub.IdRubroSeleccionado
            Me.lblNombreRubro.Text = frmRub.NombreRubroSeleccionado
        End If
    End Sub

    Private Sub seleccionar(ByVal fila As DataGridViewRow)
        If Not modoSeleccion Or fila Is Nothing Then Exit Sub
        IdProductoSeleccionado = fila.Cells(0).Value.ToString()
        DescripcionSeleccionada = fila.Cells(1).Value.ToString()
        PrecioSeleccionado = CDec(fila.Cells(2).Value)
        StockSeleccionado = CInt(fila.Cells(3).Value)
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub dgvProductos_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductos.CellDoubleClick
        If e.RowIndex >= 0 Then seleccionar(Me.dgvProductos.Rows(e.RowIndex))
    End Sub

    Private Sub elegirConEnter(sender As Object, e As KeyEventArgs) Handles dgvProductos.KeyDown, txtBuscarDescripcion.KeyDown
        If e.KeyCode = Keys.Enter AndAlso modoSeleccion Then
            e.SuppressKeyPress = True
            seleccionar(Me.dgvProductos.CurrentRow)
        End If
    End Sub

    Private Sub frmProductos_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If filtroInicial <> "" AndAlso Me.dgvProductos.Rows.Count = 1 Then seleccionar(Me.dgvProductos.Rows(0))
    End Sub

    Private Sub txtBuscarId_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarId.TextChanged
        If esEntero(Me.txtBuscarId.Text) Then
            mostrar(llenarTabla("spu_buscar_producto_X_producto", "@id_producto", CInt(Me.txtBuscarId.Text)))
        Else
            mostrar(tablaProductos)
        End If
    End Sub

    Private Sub txtBuscarDescripcion_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarDescripcion.TextChanged
        mostrar(filtrar(tablaProductos, "descripcion", Me.txtBuscarDescripcion.Text))
    End Sub

End Class
