<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFormasPago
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
        Me.txtDescripcion = New System.Windows.Forms.TextBox()
        Me.lblCap2 = New System.Windows.Forms.Label()
        Me.txtIdFormaPago = New System.Windows.Forms.TextBox()
        Me.lblCap1 = New System.Windows.Forms.Label()
        Me.lblSeccionDatos = New System.Windows.Forms.Label()
        Me.pnlGrilla = New System.Windows.Forms.Panel()
        Me.dgvFormasPago = New System.Windows.Forms.DataGridView()
        Me.pnlBusqueda = New System.Windows.Forms.Panel()
        Me.txtBuscarDescripcion = New System.Windows.Forms.TextBox()
        Me.lblCapBuscar2 = New System.Windows.Forms.Label()
        Me.txtBuscarId = New System.Windows.Forms.TextBox()
        Me.lblCapBuscar1 = New System.Windows.Forms.Label()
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
        CType(Me.dgvFormasPago, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBusqueda.SuspendLayout()
        Me.pnlEncabezado.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlDatos
        '
        Me.pnlDatos.BackColor = System.Drawing.Color.White
        Me.pnlDatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDatos.Controls.Add(Me.txtDescripcion)
        Me.pnlDatos.Controls.Add(Me.lblCap2)
        Me.pnlDatos.Controls.Add(Me.txtIdFormaPago)
        Me.pnlDatos.Controls.Add(Me.lblCap1)
        Me.pnlDatos.Controls.Add(Me.lblSeccionDatos)
        Me.pnlDatos.Location = New System.Drawing.Point(24, 444)
        Me.pnlDatos.Name = "pnlDatos"
        Me.pnlDatos.Size = New System.Drawing.Size(672, 108)
        Me.pnlDatos.TabIndex = 0
        '
        'txtDescripcion
        '
        Me.txtDescripcion.BackColor = System.Drawing.Color.White
        Me.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescripcion.Location = New System.Drawing.Point(152, 58)
        Me.txtDescripcion.MaxLength = 100
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.Size = New System.Drawing.Size(300, 23)
        Me.txtDescripcion.TabIndex = 5
        '
        'lblCap2
        '
        Me.lblCap2.AutoSize = True
        Me.lblCap2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblCap2.Location = New System.Drawing.Point(152, 40)
        Me.lblCap2.Name = "lblCap2"
        Me.lblCap2.Size = New System.Drawing.Size(69, 15)
        Me.lblCap2.TabIndex = 4
        Me.lblCap2.Text = "Descripción"
        '
        'txtIdFormaPago
        '
        Me.txtIdFormaPago.BackColor = System.Drawing.Color.White
        Me.txtIdFormaPago.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdFormaPago.Location = New System.Drawing.Point(16, 58)
        Me.txtIdFormaPago.Name = "txtIdFormaPago"
        Me.txtIdFormaPago.Size = New System.Drawing.Size(120, 23)
        Me.txtIdFormaPago.TabIndex = 3
        '
        'lblCap1
        '
        Me.lblCap1.AutoSize = True
        Me.lblCap1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblCap1.Location = New System.Drawing.Point(16, 40)
        Me.lblCap1.Name = "lblCap1"
        Me.lblCap1.Size = New System.Drawing.Size(101, 15)
        Me.lblCap1.TabIndex = 2
        Me.lblCap1.Text = "ID Forma de Pago"
        '
        'lblSeccionDatos
        '
        Me.lblSeccionDatos.AutoSize = True
        Me.lblSeccionDatos.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblSeccionDatos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblSeccionDatos.Location = New System.Drawing.Point(16, 12)
        Me.lblSeccionDatos.Name = "lblSeccionDatos"
        Me.lblSeccionDatos.Size = New System.Drawing.Size(202, 17)
        Me.lblSeccionDatos.TabIndex = 1
        Me.lblSeccionDatos.Text = "DATOS DE LA FORMA DE PAGO"
        '
        'pnlGrilla
        '
        Me.pnlGrilla.BackColor = System.Drawing.Color.White
        Me.pnlGrilla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlGrilla.Controls.Add(Me.dgvFormasPago)
        Me.pnlGrilla.Location = New System.Drawing.Point(24, 196)
        Me.pnlGrilla.Name = "pnlGrilla"
        Me.pnlGrilla.Size = New System.Drawing.Size(672, 232)
        Me.pnlGrilla.TabIndex = 6
        '
        'dgvFormasPago
        '
        Me.dgvFormasPago.AllowUserToAddRows = False
        Me.dgvFormasPago.AllowUserToDeleteRows = False
        Me.dgvFormasPago.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.dgvFormasPago.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvFormasPago.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvFormasPago.BackgroundColor = System.Drawing.Color.White
        Me.dgvFormasPago.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvFormasPago.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        Me.dgvFormasPago.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvFormasPago.ColumnHeadersHeight = 34
        Me.dgvFormasPago.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        DataGridViewCellStyle3.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(222, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvFormasPago.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvFormasPago.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvFormasPago.EnableHeadersVisualStyles = False
        Me.dgvFormasPago.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.dgvFormasPago.Location = New System.Drawing.Point(0, 0)
        Me.dgvFormasPago.MultiSelect = False
        Me.dgvFormasPago.Name = "dgvFormasPago"
        Me.dgvFormasPago.ReadOnly = True
        Me.dgvFormasPago.RowHeadersVisible = False
        Me.dgvFormasPago.RowTemplate.Height = 28
        Me.dgvFormasPago.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvFormasPago.Size = New System.Drawing.Size(670, 230)
        Me.dgvFormasPago.TabIndex = 7
        '
        'pnlBusqueda
        '
        Me.pnlBusqueda.BackColor = System.Drawing.Color.White
        Me.pnlBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlBusqueda.Controls.Add(Me.txtBuscarDescripcion)
        Me.pnlBusqueda.Controls.Add(Me.lblCapBuscar2)
        Me.pnlBusqueda.Controls.Add(Me.txtBuscarId)
        Me.pnlBusqueda.Controls.Add(Me.lblCapBuscar1)
        Me.pnlBusqueda.Controls.Add(Me.lblBuscar)
        Me.pnlBusqueda.Location = New System.Drawing.Point(24, 88)
        Me.pnlBusqueda.Name = "pnlBusqueda"
        Me.pnlBusqueda.Size = New System.Drawing.Size(672, 92)
        Me.pnlBusqueda.TabIndex = 8
        '
        'txtBuscarDescripcion
        '
        Me.txtBuscarDescripcion.BackColor = System.Drawing.Color.White
        Me.txtBuscarDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarDescripcion.Location = New System.Drawing.Point(162, 54)
        Me.txtBuscarDescripcion.Name = "txtBuscarDescripcion"
        Me.txtBuscarDescripcion.Size = New System.Drawing.Size(250, 23)
        Me.txtBuscarDescripcion.TabIndex = 13
        '
        'lblCapBuscar2
        '
        Me.lblCapBuscar2.AutoSize = True
        Me.lblCapBuscar2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapBuscar2.Location = New System.Drawing.Point(162, 36)
        Me.lblCapBuscar2.Name = "lblCapBuscar2"
        Me.lblCapBuscar2.Size = New System.Drawing.Size(69, 15)
        Me.lblCapBuscar2.TabIndex = 12
        Me.lblCapBuscar2.Text = "Descripción"
        '
        'txtBuscarId
        '
        Me.txtBuscarId.BackColor = System.Drawing.Color.White
        Me.txtBuscarId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarId.Location = New System.Drawing.Point(16, 54)
        Me.txtBuscarId.Name = "txtBuscarId"
        Me.txtBuscarId.Size = New System.Drawing.Size(130, 23)
        Me.txtBuscarId.TabIndex = 11
        '
        'lblCapBuscar1
        '
        Me.lblCapBuscar1.AutoSize = True
        Me.lblCapBuscar1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblCapBuscar1.Location = New System.Drawing.Point(16, 36)
        Me.lblCapBuscar1.Name = "lblCapBuscar1"
        Me.lblCapBuscar1.Size = New System.Drawing.Size(101, 15)
        Me.lblCapBuscar1.TabIndex = 10
        Me.lblCapBuscar1.Text = "ID Forma de Pago"
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblBuscar.Location = New System.Drawing.Point(16, 12)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(215, 17)
        Me.lblBuscar.TabIndex = 9
        Me.lblBuscar.Text = "BÚSQUEDA DE FORMAS DE PAGO"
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
        Me.btnModificar.Location = New System.Drawing.Point(300, 566)
        Me.btnModificar.Name = "btnModificar"
        Me.btnModificar.Size = New System.Drawing.Size(130, 38)
        Me.btnModificar.TabIndex = 15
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
        Me.btnBaja.Location = New System.Drawing.Point(162, 566)
        Me.btnBaja.Name = "btnBaja"
        Me.btnBaja.Size = New System.Drawing.Size(130, 38)
        Me.btnBaja.TabIndex = 16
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
        Me.btnAlta.Location = New System.Drawing.Point(24, 566)
        Me.btnAlta.Name = "btnAlta"
        Me.btnAlta.Size = New System.Drawing.Size(130, 38)
        Me.btnAlta.TabIndex = 17
        Me.btnAlta.Text = "ALTA"
        Me.btnAlta.UseVisualStyleBackColor = False
        '
        'lblAyuda
        '
        Me.lblAyuda.AutoSize = True
        Me.lblAyuda.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblAyuda.Location = New System.Drawing.Point(450, 578)
        Me.lblAyuda.Name = "lblAyuda"
        Me.lblAyuda.Size = New System.Drawing.Size(244, 15)
        Me.lblAyuda.TabIndex = 18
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
        Me.pnlEncabezado.Size = New System.Drawing.Size(720, 72)
        Me.pnlEncabezado.TabIndex = 19
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblTituloForm.ForeColor = System.Drawing.Color.White
        Me.lblTituloForm.Location = New System.Drawing.Point(24, 14)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.Size = New System.Drawing.Size(169, 30)
        Me.lblTituloForm.TabIndex = 21
        Me.lblTituloForm.Text = "Formas de Pago"
        '
        'lblSubtituloForm
        '
        Me.lblSubtituloForm.AutoSize = True
        Me.lblSubtituloForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.lblSubtituloForm.Location = New System.Drawing.Point(26, 46)
        Me.lblSubtituloForm.Name = "lblSubtituloForm"
        Me.lblSubtituloForm.Size = New System.Drawing.Size(219, 15)
        Me.lblSubtituloForm.TabIndex = 20
        Me.lblSubtituloForm.Text = "Medios de pago aceptados en las ventas"
        '
        'frmFormasPago
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(720, 628)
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
        Me.Name = "frmFormasPago"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Ventas - Formas de Pago"
        Me.pnlDatos.ResumeLayout(False)
        Me.pnlDatos.PerformLayout()
        Me.pnlGrilla.ResumeLayout(False)
        CType(Me.dgvFormasPago, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBusqueda.ResumeLayout(False)
        Me.pnlBusqueda.PerformLayout()
        Me.pnlEncabezado.ResumeLayout(False)
        Me.pnlEncabezado.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlDatos As Panel
    Friend WithEvents lblSeccionDatos As Label
    Friend WithEvents lblCap1 As Label
    Friend WithEvents txtIdFormaPago As TextBox
    Friend WithEvents lblCap2 As Label
    Friend WithEvents txtDescripcion As TextBox
    Friend WithEvents pnlGrilla As Panel
    Friend WithEvents dgvFormasPago As DataGridView
    Friend WithEvents pnlBusqueda As Panel
    Friend WithEvents lblBuscar As Label
    Friend WithEvents lblCapBuscar1 As Label
    Friend WithEvents txtBuscarId As TextBox
    Friend WithEvents lblCapBuscar2 As Label
    Friend WithEvents txtBuscarDescripcion As TextBox
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnBaja As Button
    Friend WithEvents btnAlta As Button
    Friend WithEvents lblAyuda As Label
    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents lblSubtituloForm As Label
    Friend WithEvents lblTituloForm As Label
End Class
