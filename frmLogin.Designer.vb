<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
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
        Me.btnAceptar = New System.Windows.Forms.Button()
        Me.txtPsw = New System.Windows.Forms.TextBox()
        Me.lblCapPsw = New System.Windows.Forms.Label()
        Me.lblCapUsuario = New System.Windows.Forms.Label()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.lblInstruccion = New System.Windows.Forms.Label()
        Me.lblTituloLogin = New System.Windows.Forms.Label()
        Me.pnlAcento = New System.Windows.Forms.Panel()
        Me.pnlLateral = New System.Windows.Forms.Panel()
        Me.lblMarca = New System.Windows.Forms.Label()
        Me.lblLema = New System.Windows.Forms.Label()
        Me.pnlLateral.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAceptar
        '
        Me.btnAceptar.BackColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(108, Byte), Integer))
        Me.btnAceptar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAceptar.FlatAppearance.BorderSize = 0
        Me.btnAceptar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(127, Byte), Integer))
        Me.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAceptar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAceptar.ForeColor = System.Drawing.Color.White
        Me.btnAceptar.Location = New System.Drawing.Point(300, 372)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(218, 40)
        Me.btnAceptar.TabIndex = 2
        Me.btnAceptar.Text = "ACEPTAR"
        Me.btnAceptar.UseVisualStyleBackColor = False
        '
        'txtPsw
        '
        Me.txtPsw.BackColor = System.Drawing.Color.White
        Me.txtPsw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPsw.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.txtPsw.Location = New System.Drawing.Point(300, 328)
        Me.txtPsw.Name = "txtPsw"
        Me.txtPsw.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtPsw.Size = New System.Drawing.Size(218, 27)
        Me.txtPsw.TabIndex = 1
        '
        'lblCapPsw
        '
        Me.lblCapPsw.AutoSize = True
        Me.lblCapPsw.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapPsw.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(84, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblCapPsw.Location = New System.Drawing.Point(300, 310)
        Me.lblCapPsw.Name = "lblCapPsw"
        Me.lblCapPsw.Size = New System.Drawing.Size(85, 15)
        Me.lblCapPsw.TabIndex = 2
        Me.lblCapPsw.Text = "CONTRASEÑA"
        '
        'lblCapUsuario
        '
        Me.lblCapUsuario.AutoSize = True
        Me.lblCapUsuario.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCapUsuario.Location = New System.Drawing.Point(300, 250)
        Me.lblCapUsuario.Name = "lblCapUsuario"
        Me.lblCapUsuario.Text = "USUARIO"
        '
        'txtUsuario
        '
        Me.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsuario.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.txtUsuario.Location = New System.Drawing.Point(300, 268)
        Me.txtUsuario.MaxLength = 50
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(218, 27)
        Me.txtUsuario.TabIndex = 0
        '
        'lblInstruccion
        '
        Me.lblInstruccion.AutoSize = True
        Me.lblInstruccion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(98, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblInstruccion.Location = New System.Drawing.Point(298, 78)
        Me.lblInstruccion.Name = "lblInstruccion"
        Me.lblInstruccion.Size = New System.Drawing.Size(262, 15)
        Me.lblInstruccion.TabIndex = 5
        Me.lblInstruccion.Text = "Ingresá tu usuario y contraseña."
        '
        'lblTituloLogin
        '
        Me.lblTituloLogin.AutoSize = True
        Me.lblTituloLogin.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblTituloLogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblTituloLogin.Location = New System.Drawing.Point(296, 44)
        Me.lblTituloLogin.Name = "lblTituloLogin"
        Me.lblTituloLogin.Size = New System.Drawing.Size(141, 30)
        Me.lblTituloLogin.TabIndex = 6
        Me.lblTituloLogin.Text = "Iniciar sesión"
        '
        'pnlAcento
        '
        Me.pnlAcento.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(127, Byte), Integer))
        Me.pnlAcento.Location = New System.Drawing.Point(256, 0)
        Me.pnlAcento.Name = "pnlAcento"
        Me.pnlAcento.Size = New System.Drawing.Size(4, 470)
        Me.pnlAcento.TabIndex = 7
        '
        'pnlLateral
        '
        Me.pnlLateral.BackColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(61, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.pnlLateral.Controls.Add(Me.lblMarca)
        Me.pnlLateral.Controls.Add(Me.lblLema)
        Me.pnlLateral.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlLateral.Location = New System.Drawing.Point(0, 0)
        Me.pnlLateral.Name = "pnlLateral"
        Me.pnlLateral.Size = New System.Drawing.Size(256, 470)
        Me.pnlLateral.TabIndex = 8
        '
        'lblMarca
        '
        Me.lblMarca.AutoSize = True
        Me.lblMarca.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Bold)
        Me.lblMarca.ForeColor = System.Drawing.Color.White
        Me.lblMarca.Location = New System.Drawing.Point(26, 170)
        Me.lblMarca.Name = "lblMarca"
        Me.lblMarca.Size = New System.Drawing.Size(118, 37)
        Me.lblMarca.TabIndex = 10
        Me.lblMarca.Text = "VENTAS"
        '
        'lblLema
        '
        Me.lblLema.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblLema.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(186, Byte), Integer))
        Me.lblLema.Location = New System.Drawing.Point(30, 212)
        Me.lblLema.Name = "lblLema"
        Me.lblLema.Size = New System.Drawing.Size(200, 60)
        Me.lblLema.TabIndex = 9
        Me.lblLema.Text = "Sistema de gestión de clientes, productos y ventas."
        '
        'frmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(776, 470)
        Me.Controls.Add(Me.btnAceptar)
        Me.Controls.Add(Me.txtPsw)
        Me.Controls.Add(Me.lblCapPsw)
        Me.Controls.Add(Me.lblCapUsuario)
        Me.Controls.Add(Me.txtUsuario)
        Me.Controls.Add(Me.lblInstruccion)
        Me.Controls.Add(Me.lblTituloLogin)
        Me.Controls.Add(Me.pnlAcento)
        Me.Controls.Add(Me.pnlLateral)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Ventas - Iniciar sesión"
        Me.pnlLateral.ResumeLayout(False)
        Me.pnlLateral.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAceptar As Button
    Friend WithEvents txtPsw As TextBox
    Friend WithEvents lblCapPsw As Label
    Friend WithEvents lblCapUsuario As Label
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents lblInstruccion As Label
    Friend WithEvents lblTituloLogin As Label
    Friend WithEvents pnlAcento As Panel
    Friend WithEvents pnlLateral As Panel
    Friend WithEvents lblLema As Label
    Friend WithEvents lblMarca As Label
End Class
