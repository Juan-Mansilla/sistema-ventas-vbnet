Public Class frmRubros
    Public Property modoSeleccion As Boolean = False
    Public Property IdRubroSeleccionado As String = ""
    Public Property NombreRubroSeleccionado As String = ""

    Private tablaRubros As DataTable

    Private Sub frmRubros_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblAyuda.Visible = modoSeleccion
        llenarRubros()
        obtenerNuevoId()
    End Sub

    Private Sub llenarRubros()
        tablaRubros = llenarTabla("spu_mostrar_rubros")
        mostrar(tablaRubros)
    End Sub

    Private Sub mostrar(ByVal datos As Object)
        Me.dgvRubros.DataSource = datos
        formatoColumnas(Me.dgvRubros, {"ID", "Descripción"}, {25, 75})
    End Sub

    Private Sub obtenerNuevoId()
        Me.txtIdRubro.Text = generarId("spu_generar_id_rubro", tablaRubros, "id_rubro").ToString()
    End Sub

    Private Sub limpiarCampos()
        Me.txtDescripcion.Clear()
        obtenerNuevoId()
        Me.txtDescripcion.Focus()
    End Sub

    Private Function datosValidos() As Boolean
        If Not esEntero(Me.txtIdRubro.Text) Or Me.txtDescripcion.Text.Trim = "" Then
            MsgBox("COMPLETÁ EL ID Y LA DESCRIPCIÓN DEL RUBRO", , "INFO")
            Return False
        End If
        Return True
    End Function

    Private Function leerRubro() As Rubros
        Dim rub As New Rubros
        rub.id_rubro = CInt(Me.txtIdRubro.Text)
        rub.descrip_rubro = Me.txtDescripcion.Text.Trim
        Return rub
    End Function

    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        If Not datosValidos() Then Exit Sub
        Dim rub As Rubros = leerRubro()

        If ejecutarSP("spu_alta_rubro", "@id_rubro", rub.id_rubro, "@descrip_rubro", rub.descrip_rubro) Then
            MsgBox("RUBRO CREADO CON EXITO", , "INFO")
            llenarRubros()
            limpiarCampos()
        End If
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If Not datosValidos() Then Exit Sub
        Dim rub As Rubros = leerRubro()

        If ejecutarSP("spu_modificar_rubro", "@id_rubro", rub.id_rubro, "@descrip_rubro", rub.descrip_rubro) Then
            MsgBox("RUBRO MODIFICADO CON EXITO", , "INFO")
            llenarRubros()
        End If
    End Sub

    Private Sub btnBaja_Click(sender As Object, e As EventArgs) Handles btnBaja.Click
        If Not esEntero(Me.txtIdRubro.Text) Then
            MsgBox("ELEGÍ UN RUBRO DE LA GRILLA", , "INFO")
            Exit Sub
        End If
        If MsgBox("SE DARA DE BAJA EL RUBRO " & Me.txtDescripcion.Text & ". ¿CONTINUAR?", MsgBoxStyle.YesNo, "INFO") <> MsgBoxResult.Yes Then Exit Sub

        If ejecutarSP("spu_baja_rubro", "@id_rubro", CInt(Me.txtIdRubro.Text)) Then
            MsgBox("RUBRO ELIMINADO CON EXITO", , "INFO")
            llenarRubros()
            limpiarCampos()
        End If
    End Sub

    Private Sub dgvRubros_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRubros.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim fila As DataGridViewRow = Me.dgvRubros.Rows(e.RowIndex)
        Me.txtIdRubro.Text = fila.Cells(0).Value.ToString()
        Me.txtDescripcion.Text = fila.Cells(1).Value.ToString()
    End Sub

    Private Sub seleccionar(ByVal fila As DataGridViewRow)
        If Not modoSeleccion Or fila Is Nothing Then Exit Sub
        IdRubroSeleccionado = fila.Cells(0).Value.ToString()
        NombreRubroSeleccionado = fila.Cells(1).Value.ToString()
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub dgvRubros_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRubros.CellDoubleClick
        If e.RowIndex >= 0 Then seleccionar(Me.dgvRubros.Rows(e.RowIndex))
    End Sub

    Private Sub dgvRubros_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvRubros.KeyDown
        If e.KeyCode = Keys.Enter AndAlso modoSeleccion Then
            e.SuppressKeyPress = True
            seleccionar(Me.dgvRubros.CurrentRow)
        End If
    End Sub

    Private Sub txtBuscarId_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarId.TextChanged
        If esEntero(Me.txtBuscarId.Text) Then
            mostrar(llenarTabla("spu_buscar_rubro", "@id_rubro", CInt(Me.txtBuscarId.Text)))
        Else
            mostrar(tablaRubros)
        End If
    End Sub

    Private Sub txtBuscarDescripcion_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarDescripcion.TextChanged
        mostrar(filtrar(tablaRubros, "descrip_rubro", Me.txtBuscarDescripcion.Text))
    End Sub

End Class
