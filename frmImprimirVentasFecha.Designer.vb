<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmImprimirVentasFecha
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
        Me.lblCapDesde = New System.Windows.Forms.Label()
        Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
        Me.lblCapHasta = New System.Windows.Forms.Label()
        Me.dtpHasta = New System.Windows.Forms.DateTimePicker()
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
        Me.ReportViewer1.LocalReport.ReportEmbeddedResource = "SistemaVentas.rptVentasFecha.rdlc"
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.TabIndex = 0
        '
        'pnlFiltros
        '
        Me.pnlFiltros.Controls.Add(Me.btnGenerar)
        Me.pnlFiltros.Controls.Add(Me.dtpHasta)
        Me.pnlFiltros.Controls.Add(Me.lblCapHasta)
        Me.pnlFiltros.Controls.Add(Me.dtpDesde)
        Me.pnlFiltros.Controls.Add(Me.lblCapDesde)
        Me.pnlFiltros.BackColor = System.Drawing.Color.White
        Me.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFiltros.Location = New System.Drawing.Point(0, 64)
        Me.pnlFiltros.Name = "pnlFiltros"
        Me.pnlFiltros.Size = New System.Drawing.Size(960, 60)
        Me.pnlFiltros.TabIndex = 1
        '
        'lblCapDesde
        '
        Me.lblCapDesde.AutoSize = True
        Me.lblCapDesde.ForeColor = System.Drawing.Color.FromArgb(98, 120, 113)
        Me.lblCapDesde.Location = New System.Drawing.Point(24, 8)
        Me.lblCapDesde.Name = "lblCapDesde"
        Me.lblCapDesde.TabIndex = 2
        Me.lblCapDesde.Text = "Desde"
        '
        'dtpDesde
        '
        Me.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDesde.Location = New System.Drawing.Point(24, 26)
        Me.dtpDesde.Name = "dtpDesde"
        Me.dtpDesde.Size = New System.Drawing.Size(150, 23)
        Me.dtpDesde.TabIndex = 3
        '
        'lblCapHasta
        '
        Me.lblCapHasta.AutoSize = True
        Me.lblCapHasta.ForeColor = System.Drawing.Color.FromArgb(98, 120, 113)
        Me.lblCapHasta.Location = New System.Drawing.Point(190, 8)
        Me.lblCapHasta.Name = "lblCapHasta"
        Me.lblCapHasta.TabIndex = 4
        Me.lblCapHasta.Text = "Hasta"
        '
        'dtpHasta
        '
        Me.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpHasta.Location = New System.Drawing.Point(190, 26)
        Me.dtpHasta.Name = "dtpHasta"
        Me.dtpHasta.Size = New System.Drawing.Size(150, 23)
        Me.dtpHasta.TabIndex = 5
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
        Me.btnGenerar.TabIndex = 6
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
        Me.pnlEncabezado.TabIndex = 7
        '
        'lblSubtituloForm
        '
        Me.lblSubtituloForm.AutoSize = True
        Me.lblSubtituloForm.ForeColor = System.Drawing.Color.FromArgb(150, 205, 186)
        Me.lblSubtituloForm.Location = New System.Drawing.Point(26, 38)
        Me.lblSubtituloForm.Name = "lblSubtituloForm"
        Me.lblSubtituloForm.TabIndex = 8
        Me.lblSubtituloForm.Text = "Vista previa para imprimir o exportar"
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTituloForm.ForeColor = System.Drawing.Color.White
        Me.lblTituloForm.Location = New System.Drawing.Point(24, 8)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.TabIndex = 9
        Me.lblTituloForm.Text = "Ventas por Fecha"
        '
        'frmImprimirVentasFecha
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
        Me.Name = "frmImprimirVentasFecha"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Ventas - Ventas por Fecha"
        Me.pnlFiltros.ResumeLayout(False)
        Me.pnlFiltros.PerformLayout()
        Me.pnlEncabezado.ResumeLayout(False)
        Me.pnlEncabezado.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents pnlFiltros As Panel
    Friend WithEvents lblCapDesde As Label
    Friend WithEvents dtpDesde As DateTimePicker
    Friend WithEvents lblCapHasta As Label
    Friend WithEvents dtpHasta As DateTimePicker
    Friend WithEvents btnGenerar As Button
    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents lblSubtituloForm As Label
    Friend WithEvents lblTituloForm As Label
End Class
