# Sistema de ventas

Aplicación de escritorio en Visual Basic (.NET Framework 4.8, Windows Forms) con SQL Server.

- ABM de clientes, productos, rubros, localidades y formas de pago
- Registro de ventas con control de stock
- Acceso a datos con stored procedures
- Comprobante y reportes con ReportViewer
- Backup de la base

## Cómo ejecutarlo

1. Ejecutar `SistemaVentas.sql` en SQL Server.
2. Abrir `SistemaVentas.sln` en Visual Studio y restaurar los paquetes NuGet.
3. Si el servidor no es `.\SQLEXPRESS`, definir la variable de entorno `SISTEMAVENTAS_CONNECTION` con la cadena de conexión.

Primer ingreso: `admin` / `admin`. La aplicación obliga a cambiar la contraseña antes de entrar.

## Seguridad

- Contraseñas guardadas con hash PBKDF2 y sal
- Bloqueo de 5 minutos después de 5 intentos fallidos
