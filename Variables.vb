Module Variables
    Public wid_usuario As Integer = 0
    Public wusuario As String = ""

    Public wid_venta As Integer = 0

    Public ReadOnly Property wruta_backup As String
        Get
            Dim dir As New IO.DirectoryInfo(Application.StartupPath)
            Do While dir IsNot Nothing AndAlso dir.GetFiles("*.vbproj").Length = 0
                dir = dir.Parent
            Loop
            Dim carpeta As String = If(dir Is Nothing, Application.StartupPath, dir.FullName)
            Dim carpetaBd As String = IO.Path.Combine(carpeta, "bd")
            IO.Directory.CreateDirectory(carpetaBd)
            Return IO.Path.Combine(carpetaBd, "SistemaVentas.bak")
        End Get
    End Property
End Module
