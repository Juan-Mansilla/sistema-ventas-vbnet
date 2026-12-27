Module Clases
    Class Localidades
        Public cp As String
        Public localidad As String
    End Class

    Class Rubros
        Public id_rubro As Integer
        Public descrip_rubro As String
    End Class

    Class FormasDePago
        Public id_forma_pago As Integer
        Public descrip_forma_pago As String
    End Class

    Class Clientes
        Public id_cliente As Integer
        Public razon_social As String
        Public cp As String
        Public mail As String
        Public telefono As String
    End Class

    Class Productos
        Public id_producto As Integer
        Public descripcion As String
        Public precio As Decimal
        Public stock As Integer
        Public id_rubro As Integer
    End Class

    Class Ventas
        Public id_venta As Integer
        Public id_forma_pago As Integer
        Public id_cliente As Integer
        Public id_usuario As Integer
        Public total As Decimal
    End Class

    Class DetalleVenta
        Public id_venta As Integer
        Public id_producto As Integer
        Public id_fila As Integer
        Public precio As Decimal
        Public cantidad As Integer
    End Class
End Module
