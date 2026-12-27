<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmImprimirVentasRubro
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
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.pnlFiltros = New System.Windows.Forms.Panel()
        Me.lblCapRubro = New System.Windows.Forms.Label()
        Me.txtIdRubro = New System.Windows.Forms.TextBox()
        Me.lblNombreRubro = New System.Windows.Forms.Label()
        Me.btnGenerar = New System.Windows.Forms.Button()
        Me.pnlEncabezado = New System.Windows.Forms.Panel()
        Me.lblSubtituloForm = New System.Windows.Forms.Label()
        Me.lblTituloForm = New System.Windows.Forms.Label()
        Me.pnlFiltros.SuspendLayout()
        Me.pnlEncabezado.SuspendLayout()
        Me.SuspendLayout()
        '
        'ReportViewer1
        '
        Me.ReportViewer1.BackColor = System.Drawing.Color.FromArgb(238, 244, 241)
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.LocalReport.ReportEmbeddedResource = "SistemaVentas.rptVentasRubro.rdlc"
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.TabIndex = 0
        '
        'pnlFiltros
        '
        Me.pnlFiltros.Controls.Add(Me.btnGenerar)
        Me.pnlFiltros.Controls.Add(Me.lblNombreRubro)
        Me.pnlFiltros.Controls.Add(Me.txtIdRubro)
        Me.pnlFiltros.Controls.Add(Me.lblCapRubro)
        Me.pnlFiltros.BackColor = System.Drawing.Color.White
        Me.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFiltros.Location = New System.Drawing.Point(0, 64)
        Me.pnlFiltros.Name = "pnlFiltros"
        Me.pnlFiltros.Size = New System.Drawing.Size(960, 60)
        Me.pnlFiltros.TabIndex = 1
        '
        'lblCapRubro
        '
        Me.lblCapRubro.AutoSize = True
        Me.lblCapRubro.ForeColor = System.Drawing.Color.FromArgb(98, 120, 113)
        Me.lblCapRubro.Location = New System.Drawing.Point(24, 8)
        Me.lblCapRubro.Name = "lblCapRubro"
        Me.lblCapRubro.TabIndex = 2
        Me.lblCapRubro.Text = "Rubro (Enter para buscar)"
        '
        'txtIdRubro
        '
        Me.txtIdRubro.BackColor = System.Drawing.Color.FromArgb(255, 244, 214)
        Me.txtIdRubro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIdRubro.Location = New System.Drawing.Point(24, 26)
        Me.txtIdRubro.Name = "txtIdRubro"
        Me.txtIdRubro.ReadOnly = True
        Me.txtIdRubro.Size = New System.Drawing.Size(80, 23)
        Me.txtIdRubro.TabIndex = 3
        '
        'lblNombreRubro
        '
        Me.lblNombreRubro.AutoSize = True
        Me.lblNombreRubro.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombreRubro.ForeColor = System.Drawing.Color.FromArgb(15, 61, 51)
        Me.lblNombreRubro.Location = New System.Drawing.Point(112, 29)
        Me.lblNombreRubro.Name = "lblNombreRubro"
        Me.lblNombreRubro.TabIndex = 4
        Me.lblNombreRubro.Text = "--"
        '
        'btnGenerar
        '
        Me.btnGenerar.BackColor = System.Drawing.Color.FromArgb(17, 140, 108)
        Me.btnGenerar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerar.FlatAppearance.BorderSize = 0
        Me.btnGenerar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(20, 163, 127)
        Me.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenerar.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnGenerar.ForeColor = System.Drawing.Color.White
        Me.btnGenerar.Location = New System.Drawing.Point(360, 20)
        Me.btnGenerar.Name = "btnGenerar"
        Me.btnGenerar.Size = New System.Drawing.Size(130, 32)
        Me.btnGenerar.TabIndex = 5
        Me.btnGenerar.Text = "GENERAR"
        Me.btnGenerar.UseVisualStyleBackColor = False
        '
        'pnlEncabezado
        '
        Me.pnlEncabezado.Controls.Add(Me.lblTituloForm)
        Me.pnlEncabezado.Controls.Add(Me.lblSubtituloForm)
        Me.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(15, 61, 51)
        Me.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlEncabezado.Location = New System.Drawing.Point(0, 0)
        Me.pnlEncabezado.Name = "pnlEncabezado"
        Me.pnlEncabezado.Size = New System.Drawing.Size(960, 64)
        Me.pnlEncabezado.TabIndex = 6
        '
        'lblSubtituloForm
        '
        Me.lblSubtituloForm.AutoSize = True
        Me.lblSubtituloForm.ForeColor = System.Drawing.Color.FromArgb(150, 205, 186)
        Me.lblSubtituloForm.Location = New System.Drawing.Point(26, 38)
        Me.lblSubtituloForm.Name = "lblSubtituloForm"
        Me.lblSubtituloForm.TabIndex = 7
        Me.lblSubtituloForm.Text = "Vista previa para imprimir o exportar"
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTituloForm.ForeColor = System.Drawing.Color.White
        Me.lblTituloForm.Location = New System.Drawing.Point(24, 8)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.TabIndex = 8
        Me.lblTituloForm.Text = "Ventas por Rubro"
        '
        'frmImprimirVentasRubro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(238, 244, 241)
        Me.ClientSize = New System.Drawing.Size(960, 680)
        Me.Controls.Add(Me.ReportViewer1)
        Me.Controls.Add(Me.pnlFiltros)
        Me.Controls.Add(Me.pnlEncabezado)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(31, 45, 41)
        Me.Name = "frmImprimirVentasRubro"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Ventas - Ventas por Rubro"
        Me.pnlFiltros.ResumeLayout(False)
        Me.pnlFiltros.PerformLayout()
        Me.pnlEncabezado.ResumeLayout(False)
        Me.pnlEncabezado.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents pnlFiltros As Panel
    Friend WithEvents lblCapRubro As Label
    Friend WithEvents txtIdRubro As TextBox
    Friend WithEvents lblNombreRubro As Label
    Friend WithEvents btnGenerar As Button
    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents lblSubtituloForm As Label
    Friend WithEvents lblTituloForm As Label
End Class
