<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmProductos
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlDatos = New System.Windows.Forms.Panel()
        Me.lblNombreRubro = New System.Windows.Forms.Label()
        Me.txtIdRubro = New System.Windows.Forms.TextBox()
        Me.lblRubro = New System.Windows.Forms.Label()
        Me.txtStock = New System.Windows.Forms.TextBox()
        Me.lblStock = New System.Windows.Forms.Label()
        Me.txtPrecio = New System.Windows.Forms.TextBox()
        Me.lblPrecio = New System.Windows.Forms.Label()
        Me.txtDescripcion = New System.Windows.Forms.TextBox()
        Me.lblDescripcion = New System.Windows.Forms.Label()
        Me.txtIdProducto = New System.Windows.Forms.TextBox()
        Me.lblIdProducto = New System.Windows.Forms.Label()
        Me.lblSeccionDatos = New System.Windows.Forms.Label()
        Me.pnlGrilla = New System.Windows.Forms.Panel()
        Me.dgvProductos = New System.Windows.Forms.DataGridView()
        Me.pnlBusqueda = New System.Windows.Forms.Panel()
        Me.txtBuscarDescripcion = New System.Windows.Forms.TextBox()
        Me.lblCapBuscarDescripcion = New System.Windows.Forms.Label()
        Me.txtBuscarId = New System.Windows.Forms.TextBox()
        Me.lblCapBuscarId = New System.Windows.Forms.Label()
        Me.lblBuscar = New System.Windows.Forms.Label()
        Me.btnModificar = New System.Windows.Forms.Button()
        Me.btnBaja = New System.Windows.Forms.Button()
        Me.btnAlta = New System.Windows.Forms.Button()
        Me.lblAyuda = New System.Windows.Forms.Label()
        Me.pnlEncabezado = New System.Windows.Forms.Panel()
        Me.lblTituloForm = New System.Windows.Forms.Label()
        Me.lblSubtituloForm = New System.Windows.Forms.Label()
        Me.pnlDatos.SuspendLayout()
        Me.pnlGrilla.SuspendLayout()
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBusqueda.SuspendLayout()
        Me.pnlEncabezado.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlDatos
        '
        Me.pnlDatos.BackColor = System.Drawing.Color.White
        Me.pnlDatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDatos.Controls.Add(Me.lblNombreRubro)
        Me.pnlDatos.Controls.Add(Me.txtIdRubro)
        Me.pnlDatos.Controls.Add(Me.lblRubro)
        Me.pnlDatos.Controls.Add(Me.txtStock)
        Me.pnlDatos.Controls.Add(Me.lblStock)
        Me.pnlDatos.Controls.Add(Me.txtPrecio)
        Me.pnlDatos.Controls.Add(Me.lblPrecio)
        Me.pnlDatos.Controls.Add(Me.txtDescripcion)
        Me.pnlDatos.Controls.Add(Me.lblDescripcion)
        Me.pnlDatos.Controls.Add(Me.txtIdProducto)
        Me.pnlDatos.Controls.Add(Me.lblIdProducto)
        Me.pnlDatos.Controls.Add(Me.lblSeccionDatos)
        Me.pnlDatos.Location = New System.Drawing.Point(24, 444)
        Me.pnlDatos.Name = "pnlDatos"
        Me.pnlDatos.Size = New System.Drawing.Size(812, 158)
        Me.pnlDatos.TabIndex = 0
        '
        'lblNombreRubro
        '
        Me.lblNombreRubro.AutoSize = True
        Me.lblNombreRubro.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombreRubro.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblNombreRubro.Location = New System.Drawing.Point(346, 113)
        Me.lblNombreRubro.Name = "lblNombreRubro"
        Me.lblNombreRubro.Size = New System.Drawing.Size(17, 15)
        Me.lblNombreRubro.TabIndex = 12
        Me.lblNombreRubro.Text = "--"
        '
        'txtIdRubro
        '
        Me.txtIdRubro.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.txtIdRubro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdRubro.Location = New System.Drawing.Point(258, 110)
        Me.txtIdRubro.Name = "txtIdRubro"
        Me.txtIdRubro.ReadOnly = True
        Me.txtIdRubro.Size = New System.Drawing.Size(80, 23)
        Me.txtIdRubro.TabIndex = 11
        '
        'lblRubro
        '
        Me.lblRubro.AutoSize = True
        Me.lblRubro.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblRubro.Location = New System.Drawing.Point(258, 92)
        Me.lblRubro.Name = "lblRubro"
        Me.lblRubro.Size = New System.Drawing.Size(141, 15)
        Me.lblRubro.TabIndex = 10
        Me.lblRubro.Text = "Rubro (Enter para buscar)"
        '
        'txtStock
        '
        Me.txtStock.BackColor = System.Drawing.Color.White
        Me.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStock.Location = New System.Drawing.Point(152, 110)
        Me.txtStock.Name = "txtStock"
        Me.txtStock.Size = New System.Drawing.Size(90, 23)
        Me.txtStock.TabIndex = 9
        Me.txtStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblStock
        '
        Me.lblStock.AutoSize = True
        Me.lblStock.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblStock.Location = New System.Drawing.Point(152, 92)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Size = New System.Drawing.Size(36, 15)
        Me.lblStock.TabIndex = 8
        Me.lblStock.Text = "Stock"
        '
        'txtPrecio
        '
        Me.txtPrecio.BackColor = System.Drawing.Color.White
        Me.txtPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrecio.Location = New System.Drawing.Point(16, 110)
        Me.txtPrecio.Name = "txtPrecio"
        Me.txtPrecio.Size = New System.Drawing.Size(120, 23)
        Me.txtPrecio.TabIndex = 7
        Me.txtPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPrecio
        '
        Me.lblPrecio.AutoSize = True
        Me.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblPrecio.Location = New System.Drawing.Point(16, 92)
        Me.lblPrecio.Name = "lblPrecio"
        Me.lblPrecio.Size = New System.Drawing.Size(40, 15)
        Me.lblPrecio.TabIndex = 6
        Me.lblPrecio.Text = "Precio"
        '
        'txtDescripcion
        '
        Me.txtDescripcion.BackColor = System.Drawing.Color.White
        Me.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescripcion.Location = New System.Drawing.Point(122, 58)
        Me.txtDescripcion.MaxLength = 150
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.Size = New System.Drawing.Size(360, 23)
        Me.txtDescripcion.TabIndex = 5
        '
        'lblDescripcion
        '
        Me.lblDescripcion.AutoSize = True
        Me.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblDescripcion.Location = New System.Drawing.Point(122, 40)
        Me.lblDescripcion.Name = "lblDescripcion"
        Me.lblDescripcion.Size = New System.Drawing.Size(69, 15)
        Me.lblDescripcion.TabIndex = 4
        Me.lblDescripcion.Text = "Descripción"
        '
        'txtIdProducto
        '
        Me.txtIdProducto.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtIdProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdProducto.Location = New System.Drawing.Point(16, 58)
        Me.txtIdProducto.Name = "txtIdProducto"
        Me.txtIdProducto.ReadOnly = True
        Me.txtIdProducto.Size = New System.Drawing.Size(90, 23)
        Me.txtIdProducto.TabIndex = 3
        Me.txtIdProducto.TabStop = False
        '
        'lblIdProducto
        '
        Me.lblIdProducto.AutoSize = True
        Me.lblIdProducto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblIdProducto.Location = New System.Drawing.Point(16, 40)
        Me.lblIdProducto.Name = "lblIdProducto"
        Me.lblIdProducto.Size = New System.Drawing.Size(70, 15)
        Me.lblIdProducto.TabIndex = 2
        Me.lblIdProducto.Text = "ID Producto"
        '
        'lblSeccionDatos
        '
        Me.lblSeccionDatos.AutoSize = True
        Me.lblSeccionDatos.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblSeccionDatos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblSeccionDatos.Location = New System.Drawing.Point(16, 12)
        Me.lblSeccionDatos.Name = "lblSeccionDatos"
        Me.lblSeccionDatos.Size = New System.Drawing.Size(154, 17)
        Me.lblSeccionDatos.TabIndex = 1
        Me.lblSeccionDatos.Text = "DATOS DEL PRODUCTO"
        '
        'pnlGrilla
        '
        Me.pnlGrilla.BackColor = System.Drawing.Color.White
        Me.pnlGrilla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrilla.Controls.Add(Me.dgvProductos)
        Me.pnlGrilla.Location = New System.Drawing.Point(24, 196)
        Me.pnlGrilla.Name = "pnlGrilla"
        Me.pnlGrilla.Size = New System.Drawing.Size(812, 232)
        Me.pnlGrilla.TabIndex = 13
        '
        'dgvProductos
        '
        Me.dgvProductos.AllowUserToAddRows = False
        Me.dgvProductos.AllowUserToDeleteRows = False
        Me.dgvProductos.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.dgvProductos.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProductos.BackgroundColor = System.Drawing.Color.White
        Me.dgvProductos.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvProductos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        Me.dgvProductos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvProductos.ColumnHeadersHeight = 34
        Me.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        DataGridViewCellStyle3.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvProductos.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvProductos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvProductos.EnableHeadersVisualStyles = False
        Me.dgvProductos.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.dgvProductos.Location = New System.Drawing.Point(0, 0)
        Me.dgvProductos.MultiSelect = False
        Me.dgvProductos.Name = "dgvProductos"
        Me.dgvProductos.ReadOnly = True
        Me.dgvProductos.RowHeadersVisible = False
        Me.dgvProductos.RowTemplate.Height = 28
        Me.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvProductos.Size = New System.Drawing.Size(810, 230)
        Me.dgvProductos.TabIndex = 14
        '
        'pnlBusqueda
        '
        Me.pnlBusqueda.BackColor = System.Drawing.Color.White
        Me.pnlBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBusqueda.Controls.Add(Me.txtBuscarDescripcion)
        Me.pnlBusqueda.Controls.Add(Me.lblCapBuscarDescripcion)
        Me.pnlBusqueda.Controls.Add(Me.txtBuscarId)
        Me.pnlBusqueda.Controls.Add(Me.lblCapBuscarId)
        Me.pnlBusqueda.Controls.Add(Me.lblBuscar)
        Me.pnlBusqueda.Location = New System.Drawing.Point(24, 88)
        Me.pnlBusqueda.Name = "pnlBusqueda"
        Me.pnlBusqueda.Size = New System.Drawing.Size(812, 92)
        Me.pnlBusqueda.TabIndex = 15
        '
        'txtBuscarDescripcion
        '
        Me.txtBuscarDescripcion.BackColor = System.Drawing.Color.White
        Me.txtBuscarDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarDescripcion.Location = New System.Drawing.Point(142, 54)
        Me.txtBuscarDescripcion.Name = "txtBuscarDescripcion"
        Me.txtBuscarDescripcion.Size = New System.Drawing.Size(300, 23)
        Me.txtBuscarDescripcion.TabIndex = 20
        '
        'lblCapBuscarDescripcion
        '
        Me.lblCapBuscarDescripcion.AutoSize = True
        Me.lblCapBuscarDescripcion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapBuscarDescripcion.Location = New System.Drawing.Point(142, 36)
        Me.lblCapBuscarDescripcion.Name = "lblCapBuscarDescripcion"
        Me.lblCapBuscarDescripcion.Size = New System.Drawing.Size(69, 15)
        Me.lblCapBuscarDescripcion.TabIndex = 19
        Me.lblCapBuscarDescripcion.Text = "Descripción"
        '
        'txtBuscarId
        '
        Me.txtBuscarId.BackColor = System.Drawing.Color.White
        Me.txtBuscarId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarId.Location = New System.Drawing.Point(16, 54)
        Me.txtBuscarId.Name = "txtBuscarId"
        Me.txtBuscarId.Size = New System.Drawing.Size(110, 23)
        Me.txtBuscarId.TabIndex = 18
        '
        'lblCapBuscarId
        '
        Me.lblCapBuscarId.AutoSize = True
        Me.lblCapBuscarId.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapBuscarId.Location = New System.Drawing.Point(16, 36)
        Me.lblCapBuscarId.Name = "lblCapBuscarId"
        Me.lblCapBuscarId.Size = New System.Drawing.Size(70, 15)
        Me.lblCapBuscarId.TabIndex = 17
        Me.lblCapBuscarId.Text = "ID Producto"
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblBuscar.Location = New System.Drawing.Point(16, 12)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(180, 17)
        Me.lblBuscar.TabIndex = 16
        Me.lblBuscar.Text = "BÚSQUEDA DE PRODUCTOS"
        '
        'btnModificar
        '
        Me.btnModificar.BackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnModificar.FlatAppearance.BorderSize = 0
        Me.btnModificar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(162, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnModificar.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnModificar.ForeColor = System.Drawing.Color.White
        Me.btnModificar.Location = New System.Drawing.Point(300, 616)
        Me.btnModificar.Name = "btnModificar"
        Me.btnModificar.Size = New System.Drawing.Size(130, 38)
        Me.btnModificar.TabIndex = 22
        Me.btnModificar.Text = "MODIFICAR"
        Me.btnModificar.UseVisualStyleBackColor = False
        '
        'btnBaja
        '
        Me.btnBaja.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.btnBaja.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBaja.FlatAppearance.BorderSize = 0
        Me.btnBaja.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBaja.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnBaja.ForeColor = System.Drawing.Color.White
        Me.btnBaja.Location = New System.Drawing.Point(162, 616)
        Me.btnBaja.Name = "btnBaja"
        Me.btnBaja.Size = New System.Drawing.Size(130, 38)
        Me.btnBaja.TabIndex = 23
        Me.btnBaja.Text = "BAJA"
        Me.btnBaja.UseVisualStyleBackColor = False
        '
        'btnAlta
        '
        Me.btnAlta.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.btnAlta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAlta.FlatAppearance.BorderSize = 0
        Me.btnAlta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnAlta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAlta.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnAlta.ForeColor = System.Drawing.Color.White
        Me.btnAlta.Location = New System.Drawing.Point(24, 616)
        Me.btnAlta.Name = "btnAlta"
        Me.btnAlta.Size = New System.Drawing.Size(130, 38)
        Me.btnAlta.TabIndex = 24
        Me.btnAlta.Text = "ALTA"
        Me.btnAlta.UseVisualStyleBackColor = False
        '
        'lblAyuda
        '
        Me.lblAyuda.AutoSize = True
        Me.lblAyuda.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblAyuda.Location = New System.Drawing.Point(560, 628)
        Me.lblAyuda.Name = "lblAyuda"
        Me.lblAyuda.Size = New System.Drawing.Size(244, 15)
        Me.lblAyuda.TabIndex = 25
        Me.lblAyuda.Text = "Doble clic o Enter en la grilla para seleccionar"
        '
        'pnlEncabezado
        '
        Me.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.pnlEncabezado.Controls.Add(Me.lblTituloForm)
        Me.pnlEncabezado.Controls.Add(Me.lblSubtituloForm)
        Me.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlEncabezado.Location = New System.Drawing.Point(0, 0)
        Me.pnlEncabezado.Name = "pnlEncabezado"
        Me.pnlEncabezado.Size = New System.Drawing.Size(860, 72)
        Me.pnlEncabezado.TabIndex = 26
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblTituloForm.ForeColor = System.Drawing.Color.White
        Me.lblTituloForm.Location = New System.Drawing.Point(24, 14)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.Size = New System.Drawing.Size(113, 30)
        Me.lblTituloForm.TabIndex = 28
        Me.lblTituloForm.Text = "Productos"
        '
        'lblSubtituloForm
        '
        Me.lblSubtituloForm.AutoSize = True
        Me.lblSubtituloForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.lblSubtituloForm.Location = New System.Drawing.Point(26, 46)
        Me.lblSubtituloForm.Name = "lblSubtituloForm"
        Me.lblSubtituloForm.Size = New System.Drawing.Size(196, 15)
        Me.lblSubtituloForm.TabIndex = 27
        Me.lblSubtituloForm.Text = "Artículos, precios y stock disponible"
        '
        'frmProductos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(860, 678)
        Me.Controls.Add(Me.pnlDatos)
        Me.Controls.Add(Me.pnlGrilla)
        Me.Controls.Add(Me.pnlBusqueda)
        Me.Controls.Add(Me.btnModificar)
        Me.Controls.Add(Me.btnBaja)
        Me.Controls.Add(Me.btnAlta)
        Me.Controls.Add(Me.lblAyuda)
        Me.Controls.Add(Me.pnlEncabezado)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmProductos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Ventas - Productos"
        Me.pnlDatos.ResumeLayout(False)
        Me.pnlDatos.PerformLayout()
        Me.pnlGrilla.ResumeLayout(False)
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBusqueda.ResumeLayout(False)
        Me.pnlBusqueda.PerformLayout()
        Me.pnlEncabezado.ResumeLayout(False)
        Me.pnlEncabezado.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlDatos As Panel
    Friend WithEvents lblSeccionDatos As Label
    Friend WithEvents lblIdProducto As Label
    Friend WithEvents txtIdProducto As TextBox
    Friend WithEvents lblDescripcion As Label
    Friend WithEvents txtDescripcion As TextBox
    Friend WithEvents lblPrecio As Label
    Friend WithEvents txtPrecio As TextBox
    Friend WithEvents lblStock As Label
    Friend WithEvents txtStock As TextBox
    Friend WithEvents lblRubro As Label
    Friend WithEvents txtIdRubro As TextBox
    Friend WithEvents lblNombreRubro As Label
    Friend WithEvents pnlGrilla As Panel
    Friend WithEvents dgvProductos As DataGridView
    Friend WithEvents pnlBusqueda As Panel
    Friend WithEvents lblBuscar As Label
    Friend WithEvents lblCapBuscarId As Label
    Friend WithEvents txtBuscarId As TextBox
    Friend WithEvents lblCapBuscarDescripcion As Label
    Friend WithEvents txtBuscarDescripcion As TextBox
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnBaja As Button
    Friend WithEvents btnAlta As Button
    Friend WithEvents lblAyuda As Label
    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents lblSubtituloForm As Label
    Friend WithEvents lblTituloForm As Label
End Class
