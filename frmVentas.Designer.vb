<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmVentas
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlTotal = New System.Windows.Forms.Panel()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblCapTotal = New System.Windows.Forms.Label()
        Me.pnlGrillaDetalle = New System.Windows.Forms.Panel()
        Me.dgvDetalle = New System.Windows.Forms.DataGridView()
        Me.pnlItem = New System.Windows.Forms.Panel()
        Me.btnQuitar = New System.Windows.Forms.Button()
        Me.btnAgregar = New System.Windows.Forms.Button()
        Me.lblStock = New System.Windows.Forms.Label()
        Me.txtCantidad = New System.Windows.Forms.TextBox()
        Me.lblCantidad = New System.Windows.Forms.Label()
        Me.txtPrecio = New System.Windows.Forms.TextBox()
        Me.lblPrecio = New System.Windows.Forms.Label()
        Me.txtProducto = New System.Windows.Forms.TextBox()
        Me.lblProducto = New System.Windows.Forms.Label()
        Me.txtIdProducto = New System.Windows.Forms.TextBox()
        Me.lblIdProducto = New System.Windows.Forms.Label()
        Me.lblSeccionItem = New System.Windows.Forms.Label()
        Me.pnlDatos = New System.Windows.Forms.Panel()
        Me.txtFormaPago = New System.Windows.Forms.TextBox()
        Me.txtIdFormaPago = New System.Windows.Forms.TextBox()
        Me.lblFormaPago = New System.Windows.Forms.Label()
        Me.txtCliente = New System.Windows.Forms.TextBox()
        Me.txtIdCliente = New System.Windows.Forms.TextBox()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.lblUsuario = New System.Windows.Forms.Label()
        Me.txtFecha = New System.Windows.Forms.TextBox()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.txtIdVenta = New System.Windows.Forms.TextBox()
        Me.lblIdVenta = New System.Windows.Forms.Label()
        Me.lblSeccionDatos = New System.Windows.Forms.Label()
        Me.pnlGrillaVentas = New System.Windows.Forms.Panel()
        Me.dgvVentas = New System.Windows.Forms.DataGridView()
        Me.pnlBusqueda = New System.Windows.Forms.Panel()
        Me.lblNombreRubroBuscar = New System.Windows.Forms.Label()
        Me.txtBuscarRubro = New System.Windows.Forms.TextBox()
        Me.lblCapRubro = New System.Windows.Forms.Label()
        Me.btnVerTodas = New System.Windows.Forms.Button()
        Me.btnBuscarFecha = New System.Windows.Forms.Button()
        Me.dtpHasta = New System.Windows.Forms.DateTimePicker()
        Me.lblCapHasta = New System.Windows.Forms.Label()
        Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
        Me.lblCapDesde = New System.Windows.Forms.Label()
        Me.lblBuscar = New System.Windows.Forms.Label()
        Me.btnImprimir = New System.Windows.Forms.Button()
        Me.btnBaja = New System.Windows.Forms.Button()
        Me.btnNueva = New System.Windows.Forms.Button()
        Me.pnlEncabezado = New System.Windows.Forms.Panel()
        Me.lblTituloForm = New System.Windows.Forms.Label()
        Me.lblSubtituloForm = New System.Windows.Forms.Label()
        Me.pnlTotal.SuspendLayout()
        Me.pnlGrillaDetalle.SuspendLayout()
        CType(Me.dgvDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlItem.SuspendLayout()
        Me.pnlDatos.SuspendLayout()
        Me.pnlGrillaVentas.SuspendLayout()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBusqueda.SuspendLayout()
        Me.pnlEncabezado.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTotal
        '
        Me.pnlTotal.BackColor = System.Drawing.Color.White
        Me.pnlTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlTotal.Controls.Add(Me.lblTotal)
        Me.pnlTotal.Controls.Add(Me.lblCapTotal)
        Me.pnlTotal.Location = New System.Drawing.Point(24, 606)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.Size = New System.Drawing.Size(760, 56)
        Me.pnlTotal.TabIndex = 0
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(440, 8)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(300, 38)
        Me.lblTotal.TabIndex = 2
        Me.lblTotal.Text = "$ 0,00"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblCapTotal
        '
        Me.lblCapTotal.AutoSize = True
        Me.lblCapTotal.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblCapTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblCapTotal.Location = New System.Drawing.Point(16, 18)
        Me.lblCapTotal.Name = "lblCapTotal"
        Me.lblCapTotal.Size = New System.Drawing.Size(135, 17)
        Me.lblCapTotal.TabIndex = 1
        Me.lblCapTotal.Text = "TOTAL DE LA VENTA"
        '
        'pnlGrillaDetalle
        '
        Me.pnlGrillaDetalle.BackColor = System.Drawing.Color.White
        Me.pnlGrillaDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrillaDetalle.Controls.Add(Me.dgvDetalle)
        Me.pnlGrillaDetalle.Location = New System.Drawing.Point(24, 370)
        Me.pnlGrillaDetalle.Name = "pnlGrillaDetalle"
        Me.pnlGrillaDetalle.Size = New System.Drawing.Size(760, 222)
        Me.pnlGrillaDetalle.TabIndex = 3
        '
        'dgvDetalle
        '
        Me.dgvDetalle.AllowUserToAddRows = False
        Me.dgvDetalle.AllowUserToDeleteRows = False
        Me.dgvDetalle.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.dgvDetalle.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDetalle.BackgroundColor = System.Drawing.Color.White
        Me.dgvDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        Me.dgvDetalle.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvDetalle.ColumnHeadersHeight = 34
        Me.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        DataGridViewCellStyle3.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDetalle.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDetalle.EnableHeadersVisualStyles = False
        Me.dgvDetalle.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.dgvDetalle.Location = New System.Drawing.Point(0, 0)
        Me.dgvDetalle.MultiSelect = False
        Me.dgvDetalle.Name = "dgvDetalle"
        Me.dgvDetalle.ReadOnly = True
        Me.dgvDetalle.RowHeadersVisible = False
        Me.dgvDetalle.RowTemplate.Height = 28
        Me.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDetalle.Size = New System.Drawing.Size(758, 220)
        Me.dgvDetalle.TabIndex = 4
        '
        'pnlItem
        '
        Me.pnlItem.BackColor = System.Drawing.Color.White
        Me.pnlItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlItem.Controls.Add(Me.btnQuitar)
        Me.pnlItem.Controls.Add(Me.btnAgregar)
        Me.pnlItem.Controls.Add(Me.lblStock)
        Me.pnlItem.Controls.Add(Me.txtCantidad)
        Me.pnlItem.Controls.Add(Me.lblCantidad)
        Me.pnlItem.Controls.Add(Me.txtPrecio)
        Me.pnlItem.Controls.Add(Me.lblPrecio)
        Me.pnlItem.Controls.Add(Me.txtProducto)
        Me.pnlItem.Controls.Add(Me.lblProducto)
        Me.pnlItem.Controls.Add(Me.txtIdProducto)
        Me.pnlItem.Controls.Add(Me.lblIdProducto)
        Me.pnlItem.Controls.Add(Me.lblSeccionItem)
        Me.pnlItem.Location = New System.Drawing.Point(24, 254)
        Me.pnlItem.Name = "pnlItem"
        Me.pnlItem.Size = New System.Drawing.Size(760, 102)
        Me.pnlItem.TabIndex = 5
        '
        'btnQuitar
        '
        Me.btnQuitar.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.btnQuitar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQuitar.FlatAppearance.BorderSize = 0
        Me.btnQuitar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(216, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnQuitar.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnQuitar.ForeColor = System.Drawing.Color.White
        Me.btnQuitar.Location = New System.Drawing.Point(626, 50)
        Me.btnQuitar.Name = "btnQuitar"
        Me.btnQuitar.Size = New System.Drawing.Size(116, 30)
        Me.btnQuitar.TabIndex = 18
        Me.btnQuitar.Text = "QUITAR"
        Me.btnQuitar.UseVisualStyleBackColor = False
        '
        'btnAgregar
        '
        Me.btnAgregar.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAgregar.FlatAppearance.BorderSize = 0
        Me.btnAgregar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAgregar.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnAgregar.ForeColor = System.Drawing.Color.White
        Me.btnAgregar.Location = New System.Drawing.Point(500, 50)
        Me.btnAgregar.Name = "btnAgregar"
        Me.btnAgregar.Size = New System.Drawing.Size(116, 30)
        Me.btnAgregar.TabIndex = 16
        Me.btnAgregar.Text = "AGREGAR"
        Me.btnAgregar.UseVisualStyleBackColor = False
        '
        'lblStock
        '
        Me.lblStock.AutoSize = True
        Me.lblStock.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblStock.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblStock.Location = New System.Drawing.Point(16, 80)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Size = New System.Drawing.Size(49, 13)
        Me.lblStock.TabIndex = 15
        Me.lblStock.Text = "Stock: --"
        '
        'txtCantidad
        '
        Me.txtCantidad.BackColor = System.Drawing.Color.White
        Me.txtCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCantidad.Location = New System.Drawing.Point(420, 54)
        Me.txtCantidad.Name = "txtCantidad"
        Me.txtCantidad.Size = New System.Drawing.Size(64, 23)
        Me.txtCantidad.TabIndex = 14
        Me.txtCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCantidad
        '
        Me.lblCantidad.AutoSize = True
        Me.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblCantidad.Location = New System.Drawing.Point(420, 36)
        Me.lblCantidad.Name = "lblCantidad"
        Me.lblCantidad.Size = New System.Drawing.Size(55, 15)
        Me.lblCantidad.TabIndex = 13
        Me.lblCantidad.Text = "Cantidad"
        '
        'txtPrecio
        '
        Me.txtPrecio.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrecio.Location = New System.Drawing.Point(332, 54)
        Me.txtPrecio.Name = "txtPrecio"
        Me.txtPrecio.ReadOnly = True
        Me.txtPrecio.Size = New System.Drawing.Size(80, 23)
        Me.txtPrecio.TabIndex = 12
        Me.txtPrecio.TabStop = False
        Me.txtPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPrecio
        '
        Me.lblPrecio.AutoSize = True
        Me.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblPrecio.Location = New System.Drawing.Point(332, 36)
        Me.lblPrecio.Name = "lblPrecio"
        Me.lblPrecio.Size = New System.Drawing.Size(40, 15)
        Me.lblPrecio.TabIndex = 11
        Me.lblPrecio.Text = "Precio"
        '
        'txtProducto
        '
        Me.txtProducto.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProducto.Location = New System.Drawing.Point(144, 54)
        Me.txtProducto.Name = "txtProducto"
        Me.txtProducto.ReadOnly = True
        Me.txtProducto.Size = New System.Drawing.Size(180, 23)
        Me.txtProducto.TabIndex = 10
        Me.txtProducto.TabStop = False
        '
        'lblProducto
        '
        Me.lblProducto.AutoSize = True
        Me.lblProducto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblProducto.Location = New System.Drawing.Point(144, 36)
        Me.lblProducto.Name = "lblProducto"
        Me.lblProducto.Size = New System.Drawing.Size(69, 15)
        Me.lblProducto.TabIndex = 9
        Me.lblProducto.Text = "Descripción"
        '
        'txtIdProducto
        '
        Me.txtIdProducto.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.txtIdProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdProducto.Location = New System.Drawing.Point(16, 54)
        Me.txtIdProducto.Name = "txtIdProducto"
        Me.txtIdProducto.Size = New System.Drawing.Size(120, 23)
        Me.txtIdProducto.TabIndex = 8
        '
        'lblIdProducto
        '
        Me.lblIdProducto.AutoSize = True
        Me.lblIdProducto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblIdProducto.Location = New System.Drawing.Point(16, 36)
        Me.lblIdProducto.Name = "lblIdProducto"
        Me.lblIdProducto.Size = New System.Drawing.Size(101, 15)
        Me.lblIdProducto.TabIndex = 7
        Me.lblIdProducto.Text = "Código o nombre"
        '
        'lblSeccionItem
        '
        Me.lblSeccionItem.AutoSize = True
        Me.lblSeccionItem.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblSeccionItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblSeccionItem.Location = New System.Drawing.Point(16, 12)
        Me.lblSeccionItem.Name = "lblSeccionItem"
        Me.lblSeccionItem.Size = New System.Drawing.Size(376, 17)
        Me.lblSeccionItem.TabIndex = 6
        Me.lblSeccionItem.Text = "PRODUCTOS - escribí el código o el nombre y apretá Enter"
        '
        'pnlDatos
        '
        Me.pnlDatos.BackColor = System.Drawing.Color.White
        Me.pnlDatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDatos.Controls.Add(Me.txtFormaPago)
        Me.pnlDatos.Controls.Add(Me.txtIdFormaPago)
        Me.pnlDatos.Controls.Add(Me.lblFormaPago)
        Me.pnlDatos.Controls.Add(Me.txtCliente)
        Me.pnlDatos.Controls.Add(Me.txtIdCliente)
        Me.pnlDatos.Controls.Add(Me.lblCliente)
        Me.pnlDatos.Controls.Add(Me.txtUsuario)
        Me.pnlDatos.Controls.Add(Me.lblUsuario)
        Me.pnlDatos.Controls.Add(Me.txtFecha)
        Me.pnlDatos.Controls.Add(Me.lblFecha)
        Me.pnlDatos.Controls.Add(Me.txtIdVenta)
        Me.pnlDatos.Controls.Add(Me.lblIdVenta)
        Me.pnlDatos.Controls.Add(Me.lblSeccionDatos)
        Me.pnlDatos.Location = New System.Drawing.Point(24, 88)
        Me.pnlDatos.Name = "pnlDatos"
        Me.pnlDatos.Size = New System.Drawing.Size(760, 150)
        Me.pnlDatos.TabIndex = 19
        '
        'txtFormaPago
        '
        Me.txtFormaPago.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtFormaPago.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFormaPago.Location = New System.Drawing.Point(474, 106)
        Me.txtFormaPago.Name = "txtFormaPago"
        Me.txtFormaPago.ReadOnly = True
        Me.txtFormaPago.Size = New System.Drawing.Size(270, 23)
        Me.txtFormaPago.TabIndex = 32
        Me.txtFormaPago.TabStop = False
        '
        'txtIdFormaPago
        '
        Me.txtIdFormaPago.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.txtIdFormaPago.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdFormaPago.Location = New System.Drawing.Point(408, 106)
        Me.txtIdFormaPago.Name = "txtIdFormaPago"
        Me.txtIdFormaPago.Size = New System.Drawing.Size(60, 23)
        Me.txtIdFormaPago.TabIndex = 31
        '
        'lblFormaPago
        '
        Me.lblFormaPago.AutoSize = True
        Me.lblFormaPago.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblFormaPago.Location = New System.Drawing.Point(408, 88)
        Me.lblFormaPago.Name = "lblFormaPago"
        Me.lblFormaPago.Size = New System.Drawing.Size(258, 15)
        Me.lblFormaPago.TabIndex = 30
        Me.lblFormaPago.Text = "Forma de pago (N° y Enter, o Enter para buscar)"
        '
        'txtCliente
        '
        Me.txtCliente.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCliente.Location = New System.Drawing.Point(92, 106)
        Me.txtCliente.Name = "txtCliente"
        Me.txtCliente.ReadOnly = True
        Me.txtCliente.Size = New System.Drawing.Size(300, 23)
        Me.txtCliente.TabIndex = 29
        Me.txtCliente.TabStop = False
        '
        'txtIdCliente
        '
        Me.txtIdCliente.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.txtIdCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdCliente.Location = New System.Drawing.Point(16, 106)
        Me.txtIdCliente.Name = "txtIdCliente"
        Me.txtIdCliente.Size = New System.Drawing.Size(70, 23)
        Me.txtIdCliente.TabIndex = 28
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblCliente.Location = New System.Drawing.Point(16, 88)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(215, 15)
        Me.lblCliente.TabIndex = 27
        Me.lblCliente.Text = "Cliente (N° y Enter, o Enter para buscar)"
        '
        'txtUsuario
        '
        Me.txtUsuario.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsuario.Location = New System.Drawing.Point(288, 54)
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.ReadOnly = True
        Me.txtUsuario.Size = New System.Drawing.Size(150, 23)
        Me.txtUsuario.TabIndex = 26
        Me.txtUsuario.TabStop = False
        '
        'lblUsuario
        '
        Me.lblUsuario.AutoSize = True
        Me.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblUsuario.Location = New System.Drawing.Point(288, 36)
        Me.lblUsuario.Name = "lblUsuario"
        Me.lblUsuario.Size = New System.Drawing.Size(57, 15)
        Me.lblUsuario.TabIndex = 25
        Me.lblUsuario.Text = "Vendedor"
        '
        'txtFecha
        '
        Me.txtFecha.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtFecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFecha.Location = New System.Drawing.Point(122, 54)
        Me.txtFecha.Name = "txtFecha"
        Me.txtFecha.ReadOnly = True
        Me.txtFecha.Size = New System.Drawing.Size(150, 23)
        Me.txtFecha.TabIndex = 24
        Me.txtFecha.TabStop = False
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblFecha.Location = New System.Drawing.Point(122, 36)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(38, 15)
        Me.lblFecha.TabIndex = 23
        Me.lblFecha.Text = "Fecha"
        '
        'txtIdVenta
        '
        Me.txtIdVenta.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtIdVenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdVenta.Location = New System.Drawing.Point(16, 54)
        Me.txtIdVenta.Name = "txtIdVenta"
        Me.txtIdVenta.ReadOnly = True
        Me.txtIdVenta.Size = New System.Drawing.Size(90, 23)
        Me.txtIdVenta.TabIndex = 22
        Me.txtIdVenta.TabStop = False
        '
        'lblIdVenta
        '
        Me.lblIdVenta.AutoSize = True
        Me.lblIdVenta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblIdVenta.Location = New System.Drawing.Point(16, 36)
        Me.lblIdVenta.Name = "lblIdVenta"
        Me.lblIdVenta.Size = New System.Drawing.Size(53, 15)
        Me.lblIdVenta.TabIndex = 21
        Me.lblIdVenta.Text = "N° Venta"
        '
        'lblSeccionDatos
        '
        Me.lblSeccionDatos.AutoSize = True
        Me.lblSeccionDatos.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblSeccionDatos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblSeccionDatos.Location = New System.Drawing.Point(16, 12)
        Me.lblSeccionDatos.Name = "lblSeccionDatos"
        Me.lblSeccionDatos.Size = New System.Drawing.Size(138, 17)
        Me.lblSeccionDatos.TabIndex = 20
        Me.lblSeccionDatos.Text = "DATOS DE LA VENTA"
        '
        'pnlGrillaVentas
        '
        Me.pnlGrillaVentas.BackColor = System.Drawing.Color.White
        Me.pnlGrillaVentas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrillaVentas.Controls.Add(Me.dgvVentas)
        Me.pnlGrillaVentas.Location = New System.Drawing.Point(800, 280)
        Me.pnlGrillaVentas.Name = "pnlGrillaVentas"
        Me.pnlGrillaVentas.Size = New System.Drawing.Size(356, 382)
        Me.pnlGrillaVentas.TabIndex = 33
        '
        'dgvVentas
        '
        Me.dgvVentas.AllowUserToAddRows = False
        Me.dgvVentas.AllowUserToDeleteRows = False
        Me.dgvVentas.AllowUserToResizeRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle4.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.dgvVentas.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvVentas.BackgroundColor = System.Drawing.Color.White
        Me.dgvVentas.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvVentas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle5.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dgvVentas.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvVentas.ColumnHeadersHeight = 34
        Me.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        DataGridViewCellStyle6.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvVentas.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgvVentas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvVentas.EnableHeadersVisualStyles = False
        Me.dgvVentas.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.dgvVentas.Location = New System.Drawing.Point(0, 0)
        Me.dgvVentas.MultiSelect = False
        Me.dgvVentas.Name = "dgvVentas"
        Me.dgvVentas.ReadOnly = True
        Me.dgvVentas.RowHeadersVisible = False
        Me.dgvVentas.RowTemplate.Height = 28
        Me.dgvVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvVentas.Size = New System.Drawing.Size(354, 380)
        Me.dgvVentas.TabIndex = 34
        '
        'pnlBusqueda
        '
        Me.pnlBusqueda.BackColor = System.Drawing.Color.White
        Me.pnlBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBusqueda.Controls.Add(Me.lblNombreRubroBuscar)
        Me.pnlBusqueda.Controls.Add(Me.txtBuscarRubro)
        Me.pnlBusqueda.Controls.Add(Me.lblCapRubro)
        Me.pnlBusqueda.Controls.Add(Me.btnVerTodas)
        Me.pnlBusqueda.Controls.Add(Me.btnBuscarFecha)
        Me.pnlBusqueda.Controls.Add(Me.dtpHasta)
        Me.pnlBusqueda.Controls.Add(Me.lblCapHasta)
        Me.pnlBusqueda.Controls.Add(Me.dtpDesde)
        Me.pnlBusqueda.Controls.Add(Me.lblCapDesde)
        Me.pnlBusqueda.Controls.Add(Me.lblBuscar)
        Me.pnlBusqueda.Location = New System.Drawing.Point(800, 88)
        Me.pnlBusqueda.Name = "pnlBusqueda"
        Me.pnlBusqueda.Size = New System.Drawing.Size(356, 176)
        Me.pnlBusqueda.TabIndex = 35
        '
        'lblNombreRubroBuscar
        '
        Me.lblNombreRubroBuscar.AutoSize = True
        Me.lblNombreRubroBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombreRubroBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblNombreRubroBuscar.Location = New System.Drawing.Point(94, 145)
        Me.lblNombreRubroBuscar.Name = "lblNombreRubroBuscar"
        Me.lblNombreRubroBuscar.Size = New System.Drawing.Size(17, 15)
        Me.lblNombreRubroBuscar.TabIndex = 45
        Me.lblNombreRubroBuscar.Text = "--"
        '
        'txtBuscarRubro
        '
        Me.txtBuscarRubro.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.txtBuscarRubro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarRubro.Location = New System.Drawing.Point(16, 142)
        Me.txtBuscarRubro.Name = "txtBuscarRubro"
        Me.txtBuscarRubro.ReadOnly = True
        Me.txtBuscarRubro.Size = New System.Drawing.Size(70, 23)
        Me.txtBuscarRubro.TabIndex = 44
        '
        'lblCapRubro
        '
        Me.lblCapRubro.AutoSize = True
        Me.lblCapRubro.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapRubro.Location = New System.Drawing.Point(16, 124)
        Me.lblCapRubro.Name = "lblCapRubro"
        Me.lblCapRubro.Size = New System.Drawing.Size(187, 15)
        Me.lblCapRubro.TabIndex = 43
        Me.lblCapRubro.Text = "Rubro vendido (Enter para buscar)"
        '
        'btnVerTodas
        '
        Me.btnVerTodas.BackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnVerTodas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVerTodas.FlatAppearance.BorderSize = 0
        Me.btnVerTodas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnVerTodas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVerTodas.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnVerTodas.ForeColor = System.Drawing.Color.White
        Me.btnVerTodas.Location = New System.Drawing.Point(182, 88)
        Me.btnVerTodas.Name = "btnVerTodas"
        Me.btnVerTodas.Size = New System.Drawing.Size(150, 28)
        Me.btnVerTodas.TabIndex = 42
        Me.btnVerTodas.Text = "VER TODAS"
        Me.btnVerTodas.UseVisualStyleBackColor = False
        '
        'btnBuscarFecha
        '
        Me.btnBuscarFecha.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnBuscarFecha.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBuscarFecha.FlatAppearance.BorderSize = 0
        Me.btnBuscarFecha.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnBuscarFecha.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscarFecha.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnBuscarFecha.ForeColor = System.Drawing.Color.White
        Me.btnBuscarFecha.Location = New System.Drawing.Point(16, 88)
        Me.btnBuscarFecha.Name = "btnBuscarFecha"
        Me.btnBuscarFecha.Size = New System.Drawing.Size(150, 28)
        Me.btnBuscarFecha.TabIndex = 41
        Me.btnBuscarFecha.Text = "BUSCAR POR FECHA"
        Me.btnBuscarFecha.UseVisualStyleBackColor = False
        '
        'dtpHasta
        '
        Me.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpHasta.Location = New System.Drawing.Point(182, 54)
        Me.dtpHasta.Name = "dtpHasta"
        Me.dtpHasta.Size = New System.Drawing.Size(150, 23)
        Me.dtpHasta.TabIndex = 40
        '
        'lblCapHasta
        '
        Me.lblCapHasta.AutoSize = True
        Me.lblCapHasta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapHasta.Location = New System.Drawing.Point(182, 36)
        Me.lblCapHasta.Name = "lblCapHasta"
        Me.lblCapHasta.Size = New System.Drawing.Size(37, 15)
        Me.lblCapHasta.TabIndex = 39
        Me.lblCapHasta.Text = "Hasta"
        '
        'dtpDesde
        '
        Me.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDesde.Location = New System.Drawing.Point(16, 54)
        Me.dtpDesde.Name = "dtpDesde"
        Me.dtpDesde.Size = New System.Drawing.Size(150, 23)
        Me.dtpDesde.TabIndex = 38
        '
        'lblCapDesde
        '
        Me.lblCapDesde.AutoSize = True
        Me.lblCapDesde.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapDesde.Location = New System.Drawing.Point(16, 36)
        Me.lblCapDesde.Name = "lblCapDesde"
        Me.lblCapDesde.Size = New System.Drawing.Size(39, 15)
        Me.lblCapDesde.TabIndex = 37
        Me.lblCapDesde.Text = "Desde"
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblBuscar.Location = New System.Drawing.Point(16, 12)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(151, 17)
        Me.lblBuscar.TabIndex = 36
        Me.lblBuscar.Text = "BÚSQUEDA DE VENTAS"
        '
        'btnImprimir
        '
        Me.btnImprimir.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimir.FlatAppearance.BorderSize = 0
        Me.btnImprimir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnImprimir.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnImprimir.ForeColor = System.Drawing.Color.White
        Me.btnImprimir.Location = New System.Drawing.Point(1006, 680)
        Me.btnImprimir.Name = "btnImprimir"
        Me.btnImprimir.Size = New System.Drawing.Size(150, 38)
        Me.btnImprimir.TabIndex = 46
        Me.btnImprimir.Text = "COMPROBANTE"
        Me.btnImprimir.UseVisualStyleBackColor = False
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
        Me.btnBaja.Location = New System.Drawing.Point(185, 680)
        Me.btnBaja.Name = "btnBaja"
        Me.btnBaja.Size = New System.Drawing.Size(150, 38)
        Me.btnBaja.TabIndex = 48
        Me.btnBaja.Text = "ANULAR VENTA"
        Me.btnBaja.UseVisualStyleBackColor = False
        '
        'btnNueva
        '
        Me.btnNueva.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.btnNueva.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNueva.FlatAppearance.BorderSize = 0
        Me.btnNueva.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.btnNueva.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNueva.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnNueva.ForeColor = System.Drawing.Color.White
        Me.btnNueva.Location = New System.Drawing.Point(25, 680)
        Me.btnNueva.Name = "btnNueva"
        Me.btnNueva.Size = New System.Drawing.Size(150, 38)
        Me.btnNueva.TabIndex = 49
        Me.btnNueva.Text = "NUEVA VENTA"
        Me.btnNueva.UseVisualStyleBackColor = False
        '
        'pnlEncabezado
        '
        Me.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.pnlEncabezado.Controls.Add(Me.lblTituloForm)
        Me.pnlEncabezado.Controls.Add(Me.lblSubtituloForm)
        Me.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlEncabezado.Location = New System.Drawing.Point(0, 0)
        Me.pnlEncabezado.Name = "pnlEncabezado"
        Me.pnlEncabezado.Size = New System.Drawing.Size(1180, 72)
        Me.pnlEncabezado.TabIndex = 51
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblTituloForm.ForeColor = System.Drawing.Color.White
        Me.lblTituloForm.Location = New System.Drawing.Point(24, 14)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.Size = New System.Drawing.Size(78, 30)
        Me.lblTituloForm.TabIndex = 53
        Me.lblTituloForm.Text = "Ventas"
        '
        'lblSubtituloForm
        '
        Me.lblSubtituloForm.AutoSize = True
        Me.lblSubtituloForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.lblSubtituloForm.Location = New System.Drawing.Point(26, 46)
        Me.lblSubtituloForm.Name = "lblSubtituloForm"
        Me.lblSubtituloForm.Size = New System.Drawing.Size(238, 15)
        Me.lblSubtituloForm.TabIndex = 52
        Me.lblSubtituloForm.Text = "Registro de ventas y su detalle de productos"
        '
        'frmVentas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1180, 736)
        Me.Controls.Add(Me.pnlTotal)
        Me.Controls.Add(Me.pnlGrillaDetalle)
        Me.Controls.Add(Me.pnlItem)
        Me.Controls.Add(Me.pnlDatos)
        Me.Controls.Add(Me.pnlGrillaVentas)
        Me.Controls.Add(Me.pnlBusqueda)
        Me.Controls.Add(Me.btnImprimir)
        Me.Controls.Add(Me.btnBaja)
        Me.Controls.Add(Me.btnNueva)
        Me.Controls.Add(Me.pnlEncabezado)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmVentas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Ventas - Ventas"
        Me.pnlTotal.ResumeLayout(False)
        Me.pnlTotal.PerformLayout()
        Me.pnlGrillaDetalle.ResumeLayout(False)
        CType(Me.dgvDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlItem.ResumeLayout(False)
        Me.pnlItem.PerformLayout()
        Me.pnlDatos.ResumeLayout(False)
        Me.pnlDatos.PerformLayout()
        Me.pnlGrillaVentas.ResumeLayout(False)
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBusqueda.ResumeLayout(False)
        Me.pnlBusqueda.PerformLayout()
        Me.pnlEncabezado.ResumeLayout(False)
        Me.pnlEncabezado.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTotal As Panel
    Friend WithEvents lblCapTotal As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents pnlGrillaDetalle As Panel
    Friend WithEvents dgvDetalle As DataGridView
    Friend WithEvents pnlItem As Panel
    Friend WithEvents lblSeccionItem As Label
    Friend WithEvents lblIdProducto As Label
    Friend WithEvents txtIdProducto As TextBox
    Friend WithEvents lblProducto As Label
    Friend WithEvents txtProducto As TextBox
    Friend WithEvents lblPrecio As Label
    Friend WithEvents txtPrecio As TextBox
    Friend WithEvents lblCantidad As Label
    Friend WithEvents txtCantidad As TextBox
    Friend WithEvents lblStock As Label
    Friend WithEvents btnAgregar As Button
    Friend WithEvents btnQuitar As Button
    Friend WithEvents pnlDatos As Panel
    Friend WithEvents lblSeccionDatos As Label
    Friend WithEvents lblIdVenta As Label
    Friend WithEvents txtIdVenta As TextBox
    Friend WithEvents lblFecha As Label
    Friend WithEvents txtFecha As TextBox
    Friend WithEvents lblUsuario As Label
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents lblCliente As Label
    Friend WithEvents txtIdCliente As TextBox
    Friend WithEvents txtCliente As TextBox
    Friend WithEvents lblFormaPago As Label
    Friend WithEvents txtIdFormaPago As TextBox
    Friend WithEvents txtFormaPago As TextBox
    Friend WithEvents pnlGrillaVentas As Panel
    Friend WithEvents dgvVentas As DataGridView
    Friend WithEvents pnlBusqueda As Panel
    Friend WithEvents lblBuscar As Label
    Friend WithEvents lblCapDesde As Label
    Friend WithEvents dtpDesde As DateTimePicker
    Friend WithEvents lblCapHasta As Label
    Friend WithEvents dtpHasta As DateTimePicker
    Friend WithEvents btnBuscarFecha As Button
    Friend WithEvents btnVerTodas As Button
    Friend WithEvents lblCapRubro As Label
    Friend WithEvents txtBuscarRubro As TextBox
    Friend WithEvents lblNombreRubroBuscar As Label
    Friend WithEvents btnImprimir As Button
    Friend WithEvents btnBaja As Button
    Friend WithEvents btnNueva As Button
    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents lblSubtituloForm As Label
    Friend WithEvents lblTituloForm As Label
End Class
