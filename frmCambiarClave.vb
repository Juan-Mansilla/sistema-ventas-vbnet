Public Class frmCambiarClave
    Inherits Form

    Private ReadOnly txtNueva As New TextBox With {.Left = 20, .Top = 40, .Width = 260, .UseSystemPasswordChar = True}
    Private ReadOnly txtRepetir As New TextBox With {.Left = 20, .Top = 100, .Width = 260, .UseSystemPasswordChar = True}
    Private ReadOnly btnGuardar As New Button With {.Text = "Guardar", .Left = 180, .Top = 140, .Width = 100, .Height = 30}

    Public Sub New()
        Text = "Cambiar contraseña"
        ClientSize = New Size(300, 190)
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterScreen
        MaximizeBox = False
        MinimizeBox = False
        AcceptButton = btnGuardar
        Controls.Add(New Label With {.Text = "Nueva contraseña (mínimo 8 caracteres)", .Left = 20, .Top = 18, .AutoSize = True})
        Controls.Add(txtNueva)
        Controls.Add(New Label With {.Text = "Repetir contraseña", .Left = 20, .Top = 78, .AutoSize = True})
        Controls.Add(txtRepetir)
        Controls.Add(btnGuardar)
        AddHandler btnGuardar.Click, AddressOf Guardar
    End Sub

    Private Sub Guardar(sender As Object, e As EventArgs)
        If txtNueva.Text.Length < 8 Then
            MsgBox("La contraseña debe tener al menos 8 caracteres.", , "INFO")
        ElseIf txtNueva.Text <> txtRepetir.Text Then
            MsgBox("Las contraseñas no coinciden.", , "INFO")
        ElseIf ejecutarSP("spu_cambiar_psw", "@id_usuario", wid_usuario, "@psw", CrearHash(txtNueva.Text)) Then
            DialogResult = DialogResult.OK
        End If
    End Sub
End Class
