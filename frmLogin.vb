Public Class frmLogin

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conectar()
        Me.txtUsuario.Select()
    End Sub

    Private Sub btnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click
        Dim nombre As String = Me.txtUsuario.Text.Trim
        If nombre = "" OrElse Me.txtPsw.Text = "" Then
            MsgBox("INGRESÁ USUARIO Y CONTRASEÑA", , "INFO")
            Exit Sub
        End If

        Dim dt As DataTable = llenarTabla("spu_obtener_usuario", "@usuario", nombre)
        Dim valido As Boolean = False
        If dt.Rows.Count = 1 AndAlso Not CBool(dt.Rows(0)("bloqueado")) Then
            valido = Verificar(Me.txtPsw.Text, dt.Rows(0)("psw").ToString())
            ejecutarSP(If(valido, "spu_login_correcto", "spu_login_fallido"), "@id_usuario", dt.Rows(0)("id_usuario"))
        End If

        If Not valido Then
            MsgBox("Usuario o contraseña incorrectos." & vbCrLf & "Después de 5 intentos fallidos la cuenta se bloquea 5 minutos.", , "INFO")
            Me.txtPsw.Clear()
            Me.txtPsw.Select()
            Exit Sub
        End If

        wid_usuario = CInt(dt.Rows(0)("id_usuario"))
        wusuario = dt.Rows(0)("usuario").ToString()

        If CBool(dt.Rows(0)("debe_cambiar")) Then
            Using cambio As New frmCambiarClave
                If cambio.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            End Using
        End If

        Dim frm As New frmMain
        frm.Show()
        Me.Close()
    End Sub

    Private Sub txtPsw_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPsw.KeyDown, txtUsuario.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnAceptar.PerformClick()
        End If
    End Sub

End Class
