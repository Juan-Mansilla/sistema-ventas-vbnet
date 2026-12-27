Imports Microsoft.Reporting.WinForms

Module conexion

    Public conexion As New SqlClient.SqlConnection(If(Environment.GetEnvironmentVariable("SISTEMAVENTAS_CONNECTION"),
        "Server=.\SQLEXPRESS;Database=SistemaVentas;Integrated Security=True;TrustServerCertificate=True;"))

    Public Sub conectar()
        Try
            If conexion.State <> ConnectionState.Open Then conexion.Open()
        Catch ex As Exception
            MsgBox("Error al conectar con el servidor!!!", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Function armarComando(ByVal sp As String, ByVal parametros() As Object) As SqlClient.SqlCommand
        Dim cmd As New SqlClient.SqlCommand(sp, conexion)
        cmd.CommandType = CommandType.StoredProcedure

        For i As Integer = 0 To parametros.Length - 1 Step 2
            Dim nombre As String = CStr(parametros(i))
            Dim valor As Object = parametros(i + 1)
            cmd.Parameters.AddWithValue(nombre, valor)
        Next

        Return cmd
    End Function

    Public Function llenarTabla(ByVal sp As String, ByVal ParamArray parametros() As Object) As DataTable
        Dim tabla As New DataTable
        Try
            Dim adaptador As New SqlClient.SqlDataAdapter(armarComando(sp, parametros))
            adaptador.Fill(tabla)
        Catch ex As Exception
            MostrarErrorSql(ex, "ERROR")
        End Try
        Return tabla
    End Function

    Public Function ejecutarSP(ByVal sp As String, ByVal ParamArray parametros() As Object) As Boolean
        Try
            Dim cmd As SqlClient.SqlCommand = armarComando(sp, parametros)
            Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

            If filasAfectadas = 0 Then
                MsgBox("NO EXISTE UN REGISTRO CON ESE ID O CÓDIGO. ELEGILO DE LA GRILLA.", MsgBoxStyle.Exclamation, "INFO")
                Return False
            End If
            Return True
        Catch ex As Exception
            MostrarErrorSql(ex, "ERROR")
            Return False
        End Try
    End Function

    Public Function generarId(ByVal sp As String, ByVal tabla As DataTable, ByVal columna As String,
                              ByVal ParamArray parametros() As Object) As Integer
        Dim idDelSP As Integer = 1
        Dim resultado As DataTable = llenarTabla(sp, parametros)
        If resultado.Rows.Count > 0 AndAlso Not IsDBNull(resultado.Rows(0)(0)) Then
            idDelSP = CInt(resultado.Rows(0)(0))
        End If

        Dim idSiguiente As Integer = 1
        If tabla IsNot Nothing AndAlso tabla.Rows.Count > 0 Then
            idSiguiente = CInt(tabla.Compute("MAX(" & columna & ")", "")) + 1
        End If

        Return Math.Max(idDelSP, idSiguiente)
    End Function

    Public Sub formatoColumnas(ByVal grilla As DataGridView, ByVal titulos() As String, ByVal anchos() As Integer)
        For i As Integer = 0 To titulos.Length - 1
            grilla.Columns(i).HeaderText = titulos(i)
            grilla.Columns(i).FillWeight = anchos(i)
        Next
        grilla.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    End Sub

    Public Function filtrar(ByVal tabla As DataTable, ByVal columna As String, ByVal texto As String) As DataView
        Dim vista As New DataView(tabla)
        vista.RowFilter = columna & " LIKE '%" & textoParaLike(texto) & "%'"
        Return vista
    End Function

    Public Function textoParaLike(ByVal texto As String) As String
        Dim limpio As String = ""
        For Each letra As Char In texto.Trim
            If letra = "'"c Then
                limpio &= "''"
            ElseIf "[]*%".Contains(letra) Then
                limpio &= "[" & letra & "]"
            Else
                limpio &= letra
            End If
        Next
        Return limpio
    End Function

    Public Function esEntero(ByVal texto As String) As Boolean
        Dim numero As Integer
        Return Integer.TryParse(texto.Trim, numero)
    End Function

    Public Sub mostrarReporte(ByVal visor As ReportViewer, ByVal datos As DataTable)
        visor.LocalReport.DataSources.Clear()
        visor.LocalReport.DataSources.Add(New ReportDataSource("DataSet1", datos))
        visor.SetDisplayMode(DisplayMode.PrintLayout)
        visor.RefreshReport()
    End Sub

    Public Sub MostrarErrorSql(ByVal ex As Exception, ByVal titulo As String)
        Dim numeroError As Integer = 0
        If TypeOf ex Is SqlClient.SqlException Then numeroError = CType(ex, SqlClient.SqlException).Number

        Select Case numeroError
            Case 547
                MsgBox("No se puede completar la operación porque el dato está relacionado con otra tabla." & vbCrLf & vbCrLf &
                       "Al GUARDAR: revisá que exista el rubro, la localidad (C.P.), el cliente o la forma de pago que elegiste." & vbCrLf &
                       "Al DAR DE BAJA: no se puede borrar un rubro con productos, una localidad con clientes, " &
                       "o un cliente / producto / forma de pago que figure en una venta.",
                       MsgBoxStyle.Exclamation, titulo)
            Case 2627, 2601
                MsgBox("Ya existe un registro con ese ID o código. Verificá los datos ingresados.",
                       MsgBoxStyle.Exclamation, titulo)
            Case 201
                MsgBox("Faltan datos obligatorios para completar la operación.",
                       MsgBoxStyle.Exclamation, titulo)
            Case Else
                Debug.WriteLine(ex.ToString())
                MsgBox("No se pudo completar la operación. Verificá la conexión e intentá de nuevo.", MsgBoxStyle.Critical, titulo)
        End Select
    End Sub

End Module
