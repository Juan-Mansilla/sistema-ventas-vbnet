Imports System.Security.Cryptography

Module Seguridad
    Private Const Iteraciones As Integer = 100000

    Public Function CrearHash(ByVal clave As String) As String
        Dim sal(15) As Byte
        Using generador = RandomNumberGenerator.Create()
            generador.GetBytes(sal)
        End Using
        Return Iteraciones & "." & Convert.ToBase64String(sal) & "." & Convert.ToBase64String(Derivar(clave, sal, Iteraciones))
    End Function

    Public Function Verificar(ByVal clave As String, ByVal guardado As String) As Boolean
        Dim partes() As String = guardado.Split("."c)
        If partes.Length <> 3 Then Return False
        Dim esperado() As Byte = Convert.FromBase64String(partes(2))
        Dim obtenido() As Byte = Derivar(clave, Convert.FromBase64String(partes(1)), Integer.Parse(partes(0)))
        Dim diferencia As Integer = esperado.Length Xor obtenido.Length
        For i As Integer = 0 To Math.Min(esperado.Length, obtenido.Length) - 1
            diferencia = diferencia Or (esperado(i) Xor obtenido(i))
        Next
        Return diferencia = 0
    End Function

    Private Function Derivar(ByVal clave As String, ByVal sal() As Byte, ByVal iteraciones As Integer) As Byte()
        Using kdf As New Rfc2898DeriveBytes(clave, sal, iteraciones, HashAlgorithmName.SHA256)
            Return kdf.GetBytes(32)
        End Using
    End Function
End Module
