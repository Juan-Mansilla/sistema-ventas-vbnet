Module Buscador

    Public Sub prepararBuscador(ByVal frm As Form, ByVal grilla As DataGridView, ByVal caja As TextBox,
                                ByVal filtroInicial As String, ByVal ayuda As Label, ByVal ParamArray ocultar() As Control)
        For Each control As Control In ocultar
            control.Visible = False
        Next

        ayuda.Text = "Escribí para filtrar - Enter o doble clic para elegir"
        ayuda.Location = New Point(grilla.Parent.Left, grilla.Parent.Bottom + 20)
        frm.ClientSize = New Size(frm.ClientSize.Width, ayuda.Bottom + 16)

        caja.Text = filtroInicial
        frm.ActiveControl = caja
    End Sub

End Module
