<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmClientes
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
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.lblTelefono = New System.Windows.Forms.Label()
        Me.txtMail = New System.Windows.Forms.TextBox()
        Me.lblMail = New System.Windows.Forms.Label()
        Me.lblNombreLocalidad = New System.Windows.Forms.Label()
        Me.txtCp = New System.Windows.Forms.TextBox()
        Me.lblCp = New System.Windows.Forms.Label()
        Me.txtRazonSocial = New System.Windows.Forms.TextBox()
        Me.lblRazonSocial = New System.Windows.Forms.Label()
        Me.txtIdCliente = New System.Windows.Forms.TextBox()
        Me.lblIdCliente = New System.Windows.Forms.Label()
        Me.lblSeccionDatos = New System.Windows.Forms.Label()
        Me.pnlGrilla = New System.Windows.Forms.Panel()
        Me.dgvClientes = New System.Windows.Forms.DataGridView()
        Me.pnlBusqueda = New System.Windows.Forms.Panel()
        Me.txtBuscarRazonSocial = New System.Windows.Forms.TextBox()
        Me.lblCapBuscarRazon = New System.Windows.Forms.Label()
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
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBusqueda.SuspendLayout()
        Me.pnlEncabezado.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlDatos
        '
        Me.pnlDatos.BackColor = System.Drawing.Color.White
        Me.pnlDatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDatos.Controls.Add(Me.txtTelefono)
        Me.pnlDatos.Controls.Add(Me.lblTelefono)
        Me.pnlDatos.Controls.Add(Me.txtMail)
        Me.pnlDatos.Controls.Add(Me.lblMail)
        Me.pnlDatos.Controls.Add(Me.lblNombreLocalidad)
        Me.pnlDatos.Controls.Add(Me.txtCp)
        Me.pnlDatos.Controls.Add(Me.lblCp)
        Me.pnlDatos.Controls.Add(Me.txtRazonSocial)
        Me.pnlDatos.Controls.Add(Me.lblRazonSocial)
        Me.pnlDatos.Controls.Add(Me.txtIdCliente)
        Me.pnlDatos.Controls.Add(Me.lblIdCliente)
        Me.pnlDatos.Controls.Add(Me.lblSeccionDatos)
        Me.pnlDatos.Location = New System.Drawing.Point(24, 444)
        Me.pnlDatos.Name = "pnlDatos"
        Me.pnlDatos.Size = New System.Drawing.Size(812, 158)
        Me.pnlDatos.TabIndex = 0
        '
        'txtTelefono
        '
        Me.txtTelefono.BackColor = System.Drawing.Color.White
        Me.txtTelefono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTelefono.Location = New System.Drawing.Point(362, 110)
        Me.txtTelefono.MaxLength = 20
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(196, 23)
        Me.txtTelefono.TabIndex = 12
        '
        'lblTelefono
        '
        Me.lblTelefono.AutoSize = True
        Me.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblTelefono.Location = New System.Drawing.Point(362, 92)
        Me.lblTelefono.Name = "lblTelefono"
        Me.lblTelefono.Size = New System.Drawing.Size(52, 15)
        Me.lblTelefono.TabIndex = 11
        Me.lblTelefono.Text = "Teléfono"
        '
        'txtMail
        '
        Me.txtMail.BackColor = System.Drawing.Color.White
        Me.txtMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMail.Location = New System.Drawing.Point(16, 110)
        Me.txtMail.MaxLength = 100
        Me.txtMail.Name = "txtMail"
        Me.txtMail.Size = New System.Drawing.Size(330, 23)
        Me.txtMail.TabIndex = 10
        '
        'lblMail
        '
        Me.lblMail.AutoSize = True
        Me.lblMail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblMail.Location = New System.Drawing.Point(16, 92)
        Me.lblMail.Name = "lblMail"
        Me.lblMail.Size = New System.Drawing.Size(30, 15)
        Me.lblMail.TabIndex = 9
        Me.lblMail.Text = "Mail"
        '
        'lblNombreLocalidad
        '
        Me.lblNombreLocalidad.AutoSize = True
        Me.lblNombreLocalidad.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombreLocalidad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblNombreLocalidad.Location = New System.Drawing.Point(566, 61)
        Me.lblNombreLocalidad.Name = "lblNombreLocalidad"
        Me.lblNombreLocalidad.Size = New System.Drawing.Size(17, 15)
        Me.lblNombreLocalidad.TabIndex = 8
        Me.lblNombreLocalidad.Text = "--"
        '
        'txtCp
        '
        Me.txtCp.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.txtCp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCp.Location = New System.Drawing.Point(468, 58)
        Me.txtCp.MaxLength = 10
        Me.txtCp.Name = "txtCp"
        Me.txtCp.ReadOnly = True
        Me.txtCp.Size = New System.Drawing.Size(90, 23)
        Me.txtCp.TabIndex = 7
        '
        'lblCp
        '
        Me.lblCp.AutoSize = True
        Me.lblCp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblCp.Location = New System.Drawing.Point(468, 40)
        Me.lblCp.Name = "lblCp"
        Me.lblCp.Size = New System.Drawing.Size(130, 15)
        Me.lblCp.TabIndex = 6
        Me.lblCp.Text = "C.P. (Enter para buscar)"
        '
        'txtRazonSocial
        '
        Me.txtRazonSocial.BackColor = System.Drawing.Color.White
        Me.txtRazonSocial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRazonSocial.Location = New System.Drawing.Point(122, 58)
        Me.txtRazonSocial.MaxLength = 150
        Me.txtRazonSocial.Name = "txtRazonSocial"
        Me.txtRazonSocial.Size = New System.Drawing.Size(330, 23)
        Me.txtRazonSocial.TabIndex = 5
        '
        'lblRazonSocial
        '
        Me.lblRazonSocial.AutoSize = True
        Me.lblRazonSocial.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblRazonSocial.Location = New System.Drawing.Point(122, 40)
        Me.lblRazonSocial.Name = "lblRazonSocial"
        Me.lblRazonSocial.Size = New System.Drawing.Size(73, 15)
        Me.lblRazonSocial.TabIndex = 4
        Me.lblRazonSocial.Text = "Razón Social"
        '
        'txtIdCliente
        '
        Me.txtIdCliente.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtIdCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdCliente.Location = New System.Drawing.Point(16, 58)
        Me.txtIdCliente.Name = "txtIdCliente"
        Me.txtIdCliente.ReadOnly = True
        Me.txtIdCliente.Size = New System.Drawing.Size(90, 23)
        Me.txtIdCliente.TabIndex = 3
        Me.txtIdCliente.TabStop = False
        '
        'lblIdCliente
        '
        Me.lblIdCliente.AutoSize = True
        Me.lblIdCliente.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblIdCliente.Location = New System.Drawing.Point(16, 40)
        Me.lblIdCliente.Name = "lblIdCliente"
        Me.lblIdCliente.Size = New System.Drawing.Size(58, 15)
        Me.lblIdCliente.TabIndex = 2
        Me.lblIdCliente.Text = "ID Cliente"
        '
        'lblSeccionDatos
        '
        Me.lblSeccionDatos.AutoSize = True
        Me.lblSeccionDatos.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblSeccionDatos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblSeccionDatos.Location = New System.Drawing.Point(16, 12)
        Me.lblSeccionDatos.Name = "lblSeccionDatos"
        Me.lblSeccionDatos.Size = New System.Drawing.Size(134, 17)
        Me.lblSeccionDatos.TabIndex = 1
        Me.lblSeccionDatos.Text = "DATOS DEL CLIENTE"
        '
        'pnlGrilla
        '
        Me.pnlGrilla.BackColor = System.Drawing.Color.White
        Me.pnlGrilla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrilla.Controls.Add(Me.dgvClientes)
        Me.pnlGrilla.Location = New System.Drawing.Point(24, 196)
        Me.pnlGrilla.Name = "pnlGrilla"
        Me.pnlGrilla.Size = New System.Drawing.Size(812, 232)
        Me.pnlGrilla.TabIndex = 13
        '
        'dgvClientes
        '
        Me.dgvClientes.AllowUserToAddRows = False
        Me.dgvClientes.AllowUserToDeleteRows = False
        Me.dgvClientes.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.dgvClientes.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvClientes.BackgroundColor = System.Drawing.Color.White
        Me.dgvClientes.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvClientes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        Me.dgvClientes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvClientes.ColumnHeadersHeight = 34
        Me.dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        DataGridViewCellStyle3.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvClientes.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvClientes.EnableHeadersVisualStyles = False
        Me.dgvClientes.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.dgvClientes.Location = New System.Drawing.Point(0, 0)
        Me.dgvClientes.MultiSelect = False
        Me.dgvClientes.Name = "dgvClientes"
        Me.dgvClientes.ReadOnly = True
        Me.dgvClientes.RowHeadersVisible = False
        Me.dgvClientes.RowTemplate.Height = 28
        Me.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvClientes.Size = New System.Drawing.Size(810, 230)
        Me.dgvClientes.TabIndex = 14
        '
        'pnlBusqueda
        '
        Me.pnlBusqueda.BackColor = System.Drawing.Color.White
        Me.pnlBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBusqueda.Controls.Add(Me.txtBuscarRazonSocial)
        Me.pnlBusqueda.Controls.Add(Me.lblCapBuscarRazon)
        Me.pnlBusqueda.Controls.Add(Me.txtBuscarId)
        Me.pnlBusqueda.Controls.Add(Me.lblCapBuscarId)
        Me.pnlBusqueda.Controls.Add(Me.lblBuscar)
        Me.pnlBusqueda.Location = New System.Drawing.Point(24, 88)
        Me.pnlBusqueda.Name = "pnlBusqueda"
        Me.pnlBusqueda.Size = New System.Drawing.Size(812, 92)
        Me.pnlBusqueda.TabIndex = 15
        '
        'txtBuscarRazonSocial
        '
        Me.txtBuscarRazonSocial.BackColor = System.Drawing.Color.White
        Me.txtBuscarRazonSocial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarRazonSocial.Location = New System.Drawing.Point(142, 54)
        Me.txtBuscarRazonSocial.Name = "txtBuscarRazonSocial"
        Me.txtBuscarRazonSocial.Size = New System.Drawing.Size(300, 23)
        Me.txtBuscarRazonSocial.TabIndex = 20
        '
        'lblCapBuscarRazon
        '
        Me.lblCapBuscarRazon.AutoSize = True
        Me.lblCapBuscarRazon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapBuscarRazon.Location = New System.Drawing.Point(142, 36)
        Me.lblCapBuscarRazon.Name = "lblCapBuscarRazon"
        Me.lblCapBuscarRazon.Size = New System.Drawing.Size(73, 15)
        Me.lblCapBuscarRazon.TabIndex = 19
        Me.lblCapBuscarRazon.Text = "Razón Social"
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
        Me.lblCapBuscarId.Size = New System.Drawing.Size(58, 15)
        Me.lblCapBuscarId.TabIndex = 17
        Me.lblCapBuscarId.Text = "ID Cliente"
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblBuscar.Location = New System.Drawing.Point(16, 12)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(160, 17)
        Me.lblBuscar.TabIndex = 16
        Me.lblBuscar.Text = "BÚSQUEDA DE CLIENTES"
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
        Me.lblTituloForm.Size = New System.Drawing.Size(90, 30)
        Me.lblTituloForm.TabIndex = 28
        Me.lblTituloForm.Text = "Clientes"
        '
        'lblSubtituloForm
        '
        Me.lblSubtituloForm.AutoSize = True
        Me.lblSubtituloForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.lblSubtituloForm.Location = New System.Drawing.Point(26, 46)
        Me.lblSubtituloForm.Name = "lblSubtituloForm"
        Me.lblSubtituloForm.Size = New System.Drawing.Size(190, 15)
        Me.lblSubtituloForm.TabIndex = 27
        Me.lblSubtituloForm.Text = "Clientes registrados para las ventas"
        '
        'frmClientes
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
        Me.Name = "frmClientes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Ventas - Clientes"
        Me.pnlDatos.ResumeLayout(False)
        Me.pnlDatos.PerformLayout()
        Me.pnlGrilla.ResumeLayout(False)
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBusqueda.ResumeLayout(False)
        Me.pnlBusqueda.PerformLayout()
        Me.pnlEncabezado.ResumeLayout(False)
        Me.pnlEncabezado.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlDatos As Panel
    Friend WithEvents lblSeccionDatos As Label
    Friend WithEvents lblIdCliente As Label
    Friend WithEvents txtIdCliente As TextBox
    Friend WithEvents lblRazonSocial As Label
    Friend WithEvents txtRazonSocial As TextBox
    Friend WithEvents lblCp As Label
    Friend WithEvents txtCp As TextBox
    Friend WithEvents lblNombreLocalidad As Label
    Friend WithEvents lblMail As Label
    Friend WithEvents txtMail As TextBox
    Friend WithEvents lblTelefono As Label
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents pnlGrilla As Panel
    Friend WithEvents dgvClientes As DataGridView
    Friend WithEvents pnlBusqueda As Panel
    Friend WithEvents lblBuscar As Label
    Friend WithEvents lblCapBuscarId As Label
    Friend WithEvents txtBuscarId As TextBox
    Friend WithEvents lblCapBuscarRazon As Label
    Friend WithEvents txtBuscarRazonSocial As TextBox
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnBaja As Button
    Friend WithEvents btnAlta As Button
    Friend WithEvents lblAyuda As Label
    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents lblSubtituloForm As Label
    Friend WithEvents lblTituloForm As Label
End Class
