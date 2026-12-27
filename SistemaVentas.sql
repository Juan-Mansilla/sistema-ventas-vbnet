CREATE DATABASE SistemaVentas;
GO
USE SistemaVentas;
GO

CREATE TABLE forma_de_pago (
    id_forma_pago INT PRIMARY KEY,
    descrip_forma_pago VARCHAR(100) NOT NULL
);

CREATE TABLE localidades (
    cp VARCHAR(10) PRIMARY KEY,
    localidad VARCHAR(100) NOT NULL
);

CREATE TABLE rubros (
    id_rubro INT PRIMARY KEY,
    descrip_rubro VARCHAR(100) NOT NULL
);

CREATE TABLE usuarios (
    id_usuario INT PRIMARY KEY,
    usuario VARCHAR(50) NOT NULL,
    psw VARCHAR(255) NOT NULL,
    debe_cambiar BIT NOT NULL DEFAULT 1,
    intentos INT NOT NULL DEFAULT 0,
    bloqueado_hasta DATETIME NULL
);

CREATE TABLE clientes (
    id_cliente INT PRIMARY KEY,
    razon_social VARCHAR(150) NOT NULL,
    cp VARCHAR(10) NOT NULL,
    mail VARCHAR(100),
    telefono VARCHAR(20),
    CONSTRAINT FK_clientes_localidades FOREIGN KEY (cp) REFERENCES localidades(cp)
);

CREATE TABLE productos (
    id_producto INT PRIMARY KEY,
    descripcion VARCHAR(150) NOT NULL,
    precio DECIMAL(10,2) NOT NULL,
    stock INT NOT NULL DEFAULT 0,
    id_rubro INT NOT NULL,
    CONSTRAINT FK_productos_rubros FOREIGN KEY (id_rubro) REFERENCES rubros(id_rubro)
);

CREATE TABLE ventas (
    id_venta INT PRIMARY KEY,
    fecha DATETIME NOT NULL DEFAULT GETDATE(),
    id_forma_pago INT NOT NULL,
    id_cliente INT NOT NULL,
    id_usuario INT NOT NULL,
    total DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_ventas_forma_pago FOREIGN KEY (id_forma_pago) REFERENCES forma_de_pago(id_forma_pago),
    CONSTRAINT FK_ventas_clientes FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente),
    CONSTRAINT FK_ventas_usuarios FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);

CREATE TABLE detalle_venta (
    id_venta INT NOT NULL,
    id_producto INT NOT NULL,
    id_fila INT NOT NULL,
    precio DECIMAL(10,2) NOT NULL,
    cantidad INT NOT NULL,
    precio_r DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_detalle_venta PRIMARY KEY (id_venta, id_producto),
    CONSTRAINT FK_detalle_ventas FOREIGN KEY (id_venta) REFERENCES ventas(id_venta),
    CONSTRAINT FK_detalle_productos FOREIGN KEY (id_producto) REFERENCES productos(id_producto)
);
GO

INSERT INTO forma_de_pago (id_forma_pago, descrip_forma_pago) VALUES
    (1, 'Efectivo'), (2, 'Tarjeta de débito'), (3, 'Tarjeta de crédito'), (4, 'Transferencia');

INSERT INTO localidades (cp, localidad) VALUES
    ('2000', 'Rosario'), ('3000', 'Santa Fe'), ('2132', 'Funes'), ('2121', 'Pérez'), ('2001', 'San Nicolás');

INSERT INTO rubros (id_rubro, descrip_rubro) VALUES
    (1, 'Almacén'), (2, 'Bebidas'), (3, 'Limpieza');

INSERT INTO usuarios (id_usuario, usuario, psw) VALUES (1, 'admin', '100000.M9tUjmDAF0/Bo/3xL+32rg==.TKLCmRavmomjJ5h7ZPu4z84yv4qXeNo3ZjN8KhuQDzQ=');

INSERT INTO clientes (id_cliente, razon_social, cp, mail, telefono) VALUES
    (1, 'Consumidor Final', '2000', NULL, NULL),
    (2, 'Distribuidora Litoral SRL', '2000', 'ventas@litoral.com', '341-4445566'),
    (3, 'Juan Pérez', '2132', 'juanperez@mail.com', '341-155667788');

INSERT INTO productos (id_producto, descripcion, precio, stock, id_rubro) VALUES
    (1, 'Yerba 1kg', 4500.00, 43, 1),
    (2, 'Fideos 500g', 1200.00, 67, 1),
    (3, 'Gaseosa cola 2.25L', 3200.00, 39, 2),
    (4, 'Agua mineral 2L', 1500.00, 56, 2),
    (5, 'Lavandina 1L', 1100.00, 25, 3);

INSERT INTO ventas (id_venta, fecha, id_forma_pago, id_cliente, id_usuario, total) VALUES
    (1, '2026-10-27T10:04:24', 1, 2, 1, 3600.00),
    (2, '2026-10-05T09:30:00', 3, 3, 1, 12200.00),
    (3, '2026-10-12T17:45:00', 2, 1, 1, 8200.00),
    (4, '2026-10-20T11:10:00', 4, 2, 1, 37800.00);

INSERT INTO detalle_venta (id_venta, id_producto, id_fila, precio, cantidad, precio_r) VALUES
    (1, 2, 1, 1200.00, 3, 3600.00),
    (2, 1, 1, 4500.00, 2, 9000.00),
    (2, 3, 2, 3200.00, 1, 3200.00),
    (3, 4, 1, 1500.00, 4, 6000.00),
    (3, 5, 2, 1100.00, 2, 2200.00),
    (4, 1, 1, 4500.00, 5, 22500.00),
    (4, 2, 2, 1200.00, 10, 12000.00),
    (4, 5, 3, 1100.00, 3, 3300.00);
GO

CREATE PROCEDURE spu_mostrar_forma_pago
AS
    SELECT id_forma_pago, descrip_forma_pago FROM forma_de_pago ORDER BY descrip_forma_pago;
GO

CREATE PROCEDURE spu_alta_forma_de_pago
    @id_forma_pago INT,
    @descrip_forma_pago VARCHAR(100)
AS
    INSERT INTO forma_de_pago (id_forma_pago, descrip_forma_pago)
    VALUES (@id_forma_pago, @descrip_forma_pago);
GO

CREATE PROCEDURE spu_modificar_forma_de_pago
    @id_forma_pago INT,
    @descrip_forma_pago VARCHAR(100)
AS
    UPDATE forma_de_pago SET descrip_forma_pago = @descrip_forma_pago
    WHERE id_forma_pago = @id_forma_pago;
GO

CREATE PROCEDURE spu_baja_forma_de_pago
    @id_forma_pago INT
AS
    DELETE FROM forma_de_pago WHERE id_forma_pago = @id_forma_pago;
GO

CREATE PROCEDURE spu_generar_id_forma_de_pago
AS
    SELECT ISNULL(MAX(id_forma_pago), 0) + 1 AS nuevo_id FROM forma_de_pago;
GO

CREATE PROCEDURE spu_mostrar_localidades
AS
    SELECT cp, localidad FROM localidades ORDER BY localidad;
GO

CREATE PROCEDURE spu_alta_localidad
    @cp VARCHAR(10),
    @localidad VARCHAR(100)
AS
    INSERT INTO localidades (cp, localidad) VALUES (@cp, @localidad);
GO

CREATE PROCEDURE spu_modificar_localidad
    @cp VARCHAR(10),
    @localidad VARCHAR(100)
AS
    UPDATE localidades SET localidad = @localidad WHERE cp = @cp;
GO

CREATE PROCEDURE spu_baja_localidad
    @cp VARCHAR(10)
AS
    DELETE FROM localidades WHERE cp = @cp;
GO

CREATE PROCEDURE spu_buscar_localidad_X_cp
    @cp VARCHAR(10)
AS
    SELECT cp, localidad FROM localidades WHERE cp = @cp;
GO

CREATE PROCEDURE spu_mostrar_rubros
AS
    SELECT id_rubro, descrip_rubro FROM rubros ORDER BY descrip_rubro;
GO

CREATE PROCEDURE spu_alta_rubro
    @id_rubro INT,
    @descrip_rubro VARCHAR(100)
AS
    INSERT INTO rubros (id_rubro, descrip_rubro) VALUES (@id_rubro, @descrip_rubro);
GO

CREATE PROCEDURE spu_modificar_rubro
    @id_rubro INT,
    @descrip_rubro VARCHAR(100)
AS
    UPDATE rubros SET descrip_rubro = @descrip_rubro WHERE id_rubro = @id_rubro;
GO

CREATE PROCEDURE spu_baja_rubro
    @id_rubro INT
AS
    DELETE FROM rubros WHERE id_rubro = @id_rubro;
GO

CREATE PROCEDURE spu_generar_id_rubro
AS
    SELECT ISNULL(MAX(id_rubro), 0) + 1 AS nuevo_id FROM rubros;
GO

CREATE PROCEDURE spu_obtener_usuario
    @usuario VARCHAR(50)
AS
    SELECT id_usuario, usuario, psw, debe_cambiar,
           CAST(CASE WHEN bloqueado_hasta > GETDATE() THEN 1 ELSE 0 END AS BIT) AS bloqueado
    FROM usuarios WHERE usuario = @usuario;
GO

CREATE PROCEDURE spu_login_fallido
    @id_usuario INT
AS
    UPDATE usuarios
    SET bloqueado_hasta = CASE WHEN intentos >= 4 THEN DATEADD(MINUTE, 5, GETDATE()) ELSE bloqueado_hasta END,
        intentos = CASE WHEN intentos >= 4 THEN 0 ELSE intentos + 1 END
    WHERE id_usuario = @id_usuario;
GO

CREATE PROCEDURE spu_login_correcto
    @id_usuario INT
AS
    UPDATE usuarios SET intentos = 0, bloqueado_hasta = NULL WHERE id_usuario = @id_usuario;
GO

CREATE PROCEDURE spu_cambiar_psw
    @id_usuario INT,
    @psw VARCHAR(255)
AS
    UPDATE usuarios SET psw = @psw, debe_cambiar = 0 WHERE id_usuario = @id_usuario;
GO

CREATE PROCEDURE spu_mostrar_clientes
AS
    SELECT c.id_cliente, c.razon_social, c.cp, l.localidad, c.mail, c.telefono
    FROM clientes c
    JOIN localidades l ON l.cp = c.cp
    ORDER BY c.razon_social;
GO

CREATE PROCEDURE spu_alta_clientes
    @id_cliente INT,
    @razon_social VARCHAR(150),
    @cp VARCHAR(10),
    @mail VARCHAR(100) = NULL,
    @telefono VARCHAR(20) = NULL
AS
    INSERT INTO clientes (id_cliente, razon_social, cp, mail, telefono)
    VALUES (@id_cliente, @razon_social, @cp, @mail, @telefono);
GO

CREATE PROCEDURE spu_modificar_clientes
    @id_cliente INT,
    @razon_social VARCHAR(150),
    @cp VARCHAR(10),
    @mail VARCHAR(100) = NULL,
    @telefono VARCHAR(20) = NULL
AS
    UPDATE clientes
    SET razon_social = @razon_social, cp = @cp, mail = @mail, telefono = @telefono
    WHERE id_cliente = @id_cliente;
GO

CREATE PROCEDURE spu_baja_clientes
    @id_cliente INT
AS
    DELETE FROM clientes WHERE id_cliente = @id_cliente;
GO

CREATE PROCEDURE spu_generar_id_cliente
AS
    SELECT ISNULL(MAX(id_cliente), 0) + 1 AS nuevo_id FROM clientes;
GO

CREATE PROCEDURE spu_mostrar_productos
AS
    SELECT p.id_producto, p.descripcion, p.precio, p.stock, p.id_rubro, r.descrip_rubro
    FROM productos p
    JOIN rubros r ON r.id_rubro = p.id_rubro
    ORDER BY p.descripcion;
GO

CREATE PROCEDURE spu_alta_producto
    @id_producto INT,
    @descripcion VARCHAR(150),
    @precio DECIMAL(10,2),
    @stock INT,
    @id_rubro INT
AS
    INSERT INTO productos (id_producto, descripcion, precio, stock, id_rubro)
    VALUES (@id_producto, @descripcion, @precio, @stock, @id_rubro);
GO

CREATE PROCEDURE spu_modificar_producto
    @id_producto INT,
    @descripcion VARCHAR(150),
    @precio DECIMAL(10,2),
    @stock INT,
    @id_rubro INT
AS
    UPDATE productos
    SET descripcion = @descripcion, precio = @precio, stock = @stock, id_rubro = @id_rubro
    WHERE id_producto = @id_producto;
GO

CREATE PROCEDURE spu_baja_producto
    @id_producto INT
AS
    DELETE FROM productos WHERE id_producto = @id_producto;
GO

CREATE PROCEDURE spu_generar_id_producto
AS
    SELECT ISNULL(MAX(id_producto), 0) + 1 AS nuevo_id FROM productos;
GO

CREATE PROCEDURE spu_mostrar_ventas
AS
    SELECT v.id_venta, v.fecha, v.id_cliente, c.razon_social,
           v.id_forma_pago, f.descrip_forma_pago,
           v.id_usuario, u.usuario, v.total
    FROM ventas v
    JOIN clientes c ON c.id_cliente = v.id_cliente
    JOIN forma_de_pago f ON f.id_forma_pago = v.id_forma_pago
    JOIN usuarios u ON u.id_usuario = v.id_usuario
    ORDER BY v.fecha DESC, v.id_venta DESC;
GO

CREATE PROCEDURE spu_alta_ventas
    @id_venta INT,
    @id_forma_pago INT,
    @id_cliente INT,
    @id_usuario INT,
    @total DECIMAL(10,2)
AS
    INSERT INTO ventas (id_venta, fecha, id_forma_pago, id_cliente, id_usuario, total)
    VALUES (@id_venta, GETDATE(), @id_forma_pago, @id_cliente, @id_usuario, @total);
GO

CREATE PROCEDURE spu_modificar_ventas
    @id_venta INT,
    @id_forma_pago INT,
    @id_cliente INT,
    @total DECIMAL(10,2)
AS
    UPDATE ventas
    SET id_forma_pago = @id_forma_pago, id_cliente = @id_cliente, total = @total
    WHERE id_venta = @id_venta;
GO

CREATE PROCEDURE spu_baja_ventas
    @id_venta INT
AS
    UPDATE p
    SET p.stock = p.stock + d.cantidad
    FROM productos p
    JOIN detalle_venta d ON d.id_producto = p.id_producto
    WHERE d.id_venta = @id_venta;

    DELETE FROM detalle_venta WHERE id_venta = @id_venta;
    DELETE FROM ventas WHERE id_venta = @id_venta;
GO

CREATE PROCEDURE spu_generar_id_venta
AS
    SELECT ISNULL(MAX(id_venta), 0) + 1 AS nuevo_id FROM ventas;
GO

CREATE PROCEDURE spu_mostrar_detalle_venta
    @id_venta INT
AS
    SELECT d.id_venta, d.id_fila, d.id_producto, p.descripcion,
           d.precio, d.cantidad, d.precio_r
    FROM detalle_venta d
    JOIN productos p ON p.id_producto = d.id_producto
    WHERE d.id_venta = @id_venta
    ORDER BY d.id_fila;
GO

CREATE PROCEDURE spu_alta_detalle_venta
    @id_venta INT,
    @id_producto INT,
    @id_fila INT,
    @precio DECIMAL(10,2),
    @cantidad INT
AS
    INSERT INTO detalle_venta (id_venta, id_producto, id_fila, precio, cantidad, precio_r)
    VALUES (@id_venta, @id_producto, @id_fila, @precio, @cantidad, @precio * @cantidad);

    UPDATE productos SET stock = stock - @cantidad WHERE id_producto = @id_producto;
GO

CREATE PROCEDURE spu_modificar_detalle_venta
    @id_venta INT,
    @id_producto INT,
    @precio DECIMAL(10,2),
    @cantidad INT
AS
    DECLARE @cant_anterior INT;
    SELECT @cant_anterior = cantidad
    FROM detalle_venta
    WHERE id_venta = @id_venta AND id_producto = @id_producto;

    UPDATE productos
    SET stock = stock + @cant_anterior - @cantidad
    WHERE id_producto = @id_producto;

    UPDATE detalle_venta
    SET precio = @precio, cantidad = @cantidad, precio_r = @precio * @cantidad
    WHERE id_venta = @id_venta AND id_producto = @id_producto;
GO

CREATE PROCEDURE spu_baja_detalle_venta
    @id_venta INT,
    @id_producto INT
AS
    DECLARE @cantidad INT;
    SELECT @cantidad = cantidad
    FROM detalle_venta
    WHERE id_venta = @id_venta AND id_producto = @id_producto;

    UPDATE productos SET stock = stock + @cantidad WHERE id_producto = @id_producto;

    DELETE FROM detalle_venta WHERE id_venta = @id_venta AND id_producto = @id_producto;
GO

CREATE PROCEDURE spu_generar_id_fila
    @id_venta INT
AS
    SELECT ISNULL(MAX(id_fila), 0) + 1 AS nuevo_id FROM detalle_venta WHERE id_venta = @id_venta;
GO

CREATE PROCEDURE spu_imprimir_comprobante
    @id_venta INT
AS
    SELECT
        v.id_venta, v.fecha,
        c.id_cliente, c.razon_social, c.cp, l.localidad, c.mail, c.telefono,
        f.descrip_forma_pago, u.usuario AS vendedor, v.total,
        d.id_fila, d.id_producto, p.descripcion, r.descrip_rubro,
        d.cantidad, d.precio AS precio_unitario, d.precio_r AS subtotal
    FROM ventas v
    JOIN clientes c ON c.id_cliente = v.id_cliente
    JOIN localidades l ON l.cp = c.cp
    JOIN forma_de_pago f ON f.id_forma_pago = v.id_forma_pago
    JOIN usuarios u ON u.id_usuario = v.id_usuario
    JOIN detalle_venta d ON d.id_venta = v.id_venta
    JOIN productos p ON p.id_producto = d.id_producto
    JOIN rubros r ON r.id_rubro = p.id_rubro
    WHERE v.id_venta = @id_venta
    ORDER BY d.id_fila;
GO

CREATE PROCEDURE spu_reporte_lista_precios
AS
    SELECT r.descrip_rubro, p.id_producto, p.descripcion, p.precio, p.stock
    FROM productos p
    JOIN rubros r ON r.id_rubro = p.id_rubro
    ORDER BY r.descrip_rubro, p.descripcion;
GO

CREATE PROCEDURE spu_reporte_ventas_por_fecha
    @desde DATE,
    @hasta DATE
AS
    SELECT v.id_venta, v.fecha, c.razon_social, f.descrip_forma_pago, v.total
    FROM ventas v
    JOIN clientes c ON c.id_cliente = v.id_cliente
    JOIN forma_de_pago f ON f.id_forma_pago = v.id_forma_pago
    WHERE CONVERT(DATE, v.fecha) BETWEEN @desde AND @hasta
    ORDER BY v.fecha;
GO

CREATE PROCEDURE spu_reporte_ventas_por_rubro
    @id_rubro INT
AS
    SELECT r.descrip_rubro, v.id_venta, v.fecha, p.descripcion,
           d.cantidad, d.precio, d.precio_r
    FROM detalle_venta d
    JOIN ventas v ON v.id_venta = d.id_venta
    JOIN productos p ON p.id_producto = d.id_producto
    JOIN rubros r ON r.id_rubro = p.id_rubro
    WHERE r.id_rubro = @id_rubro
    ORDER BY v.fecha;
GO

CREATE PROCEDURE spu_buscar_localidad_X_localidad
    @localidad VARCHAR(100)
AS
    SELECT cp, localidad FROM localidades
    WHERE localidad LIKE '%' + @localidad + '%'
    ORDER BY localidad;
GO

CREATE PROCEDURE spu_buscar_cliente_X_venta
    @id_cliente INT
AS
    SELECT c.id_cliente, c.razon_social, c.cp, l.localidad, c.mail, c.telefono
    FROM clientes c
    JOIN localidades l ON l.cp = c.cp
    WHERE c.id_cliente = @id_cliente;
GO

CREATE PROCEDURE spu_buscar_forma_pago
    @id_forma_pago INT
AS
    SELECT id_forma_pago, descrip_forma_pago FROM forma_de_pago WHERE id_forma_pago = @id_forma_pago;
GO

CREATE PROCEDURE spu_buscar_forma_pago_X_venta
    @id_forma_pago INT
AS
    SELECT descrip_forma_pago FROM forma_de_pago WHERE id_forma_pago = @id_forma_pago;
GO

CREATE PROCEDURE spu_buscar_producto_X_producto
    @id_producto INT
AS
    SELECT p.id_producto, p.descripcion, p.precio, p.stock, p.id_rubro, r.descrip_rubro
    FROM productos p
    JOIN rubros r ON r.id_rubro = p.id_rubro
    WHERE p.id_producto = @id_producto;
GO

CREATE PROCEDURE spu_buscar_producto_X_detalle_venta
    @id_producto INT
AS
    SELECT id_producto, descripcion, precio, stock FROM productos WHERE id_producto = @id_producto;
GO

CREATE PROCEDURE spu_buscar_rubro
    @id_rubro INT
AS
    SELECT id_rubro, descrip_rubro FROM rubros WHERE id_rubro = @id_rubro;
GO

CREATE PROCEDURE spu_buscar_rubro_X_producto
    @id_rubro INT
AS
    SELECT descrip_rubro FROM rubros WHERE id_rubro = @id_rubro;
GO

CREATE PROCEDURE spu_buscar_usuario_X_venta
    @id_usuario INT
AS
    SELECT id_usuario, usuario FROM usuarios WHERE id_usuario = @id_usuario;
GO

CREATE PROCEDURE spu_buscar_ventas_X_fecha
    @desde DATE,
    @hasta DATE
AS
    SELECT v.id_venta, v.fecha, c.razon_social, f.descrip_forma_pago, v.total
    FROM ventas v
    JOIN clientes c ON c.id_cliente = v.id_cliente
    JOIN forma_de_pago f ON f.id_forma_pago = v.id_forma_pago
    WHERE CONVERT(DATE, v.fecha) BETWEEN @desde AND @hasta
    ORDER BY v.fecha;
GO

CREATE PROCEDURE spu_buscar_ventas_X_rubro
    @id_rubro INT
AS
    SELECT DISTINCT v.id_venta, v.fecha, c.razon_social, v.total
    FROM ventas v
    JOIN clientes c ON c.id_cliente = v.id_cliente
    JOIN detalle_venta d ON d.id_venta = v.id_venta
    JOIN productos p ON p.id_producto = d.id_producto
    WHERE p.id_rubro = @id_rubro
    ORDER BY v.fecha;
GO

CREATE PROCEDURE spu_buscar_localidad_X_cp_parcial
    @cp VARCHAR(10)
AS
    SELECT cp, localidad FROM localidades
    WHERE cp LIKE @cp + '%'
    ORDER BY cp;
GO

CREATE PROCEDURE spu_buscar_rubro_X_descripcion
    @descrip_rubro VARCHAR(100)
AS
    SELECT id_rubro, descrip_rubro FROM rubros
    WHERE descrip_rubro LIKE '%' + @descrip_rubro + '%'
    ORDER BY descrip_rubro;
GO

CREATE PROCEDURE spu_buscar_forma_pago_X_descripcion
    @descrip_forma_pago VARCHAR(100)
AS
    SELECT id_forma_pago, descrip_forma_pago FROM forma_de_pago
    WHERE descrip_forma_pago LIKE '%' + @descrip_forma_pago + '%'
    ORDER BY descrip_forma_pago;
GO

CREATE PROCEDURE spu_buscar_cliente_X_razon_social
    @razon_social VARCHAR(150)
AS
    SELECT c.id_cliente, c.razon_social, c.cp, l.localidad, c.mail, c.telefono
    FROM clientes c
    JOIN localidades l ON l.cp = c.cp
    WHERE c.razon_social LIKE '%' + @razon_social + '%'
    ORDER BY c.razon_social;
GO

CREATE PROCEDURE spu_buscar_producto_X_descripcion
    @descripcion VARCHAR(150)
AS
    SELECT p.id_producto, p.descripcion, p.precio, p.stock, p.id_rubro, r.descrip_rubro
    FROM productos p
    JOIN rubros r ON r.id_rubro = p.id_rubro
    WHERE p.descripcion LIKE '%' + @descripcion + '%'
    ORDER BY p.descripcion;
GO

CREATE PROCEDURE spu_backup_full
    @ruta VARCHAR(500)
AS
    BACKUP DATABASE SistemaVentas
    TO DISK = @ruta
    WITH FORMAT, INIT, NAME = 'Backup completo SistemaVentas';
GO