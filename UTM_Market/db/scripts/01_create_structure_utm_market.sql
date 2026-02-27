SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE [developer_UTM_JEM];
GO

-- Tabla: Producto
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto](
        [ProductoID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Nombre] NVARCHAR(100) NOT NULL,
        [SKU] VARCHAR(20) NOT NULL UNIQUE,
        [Marca] NVARCHAR(50) NULL,
        [Precio] DECIMAL(19,4) NOT NULL,
        [Stock] INT NOT NULL,
        CONSTRAINT CHK_Producto_Precio CHECK ([Precio] >= 0),
        CONSTRAINT CHK_Producto_Stock CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla Producto creada.';
END
GO

-- Tabla: Venta
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta](
        [VentaID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Folio] VARCHAR(20) NOT NULL UNIQUE,
        [FechaVenta] DATETIME NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT NOT NULL,
        [TotalVenta] DECIMAL(19,4) NOT NULL,
        [Estatus] TINYINT NOT NULL,
        CONSTRAINT CHK_Venta_Estatus CHECK ([Estatus] IN (1, 2, 3)),
        -- 1: Pendiente, 2: Completada, 3: Cancelada
        CONSTRAINT CHK_Venta_TotalArticulos CHECK ([TotalArticulos] >= 0),
        CONSTRAINT CHK_Venta_TotalVenta CHECK ([TotalVenta] >= 0)
    );
    PRINT 'Tabla Venta creada.';
END
GO

-- Tabla: Detalle_Venta
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Detalle_Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Detalle_Venta](
        [DetalleID] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [VentaID] INT NOT NULL,
        [ProductoID] INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad] INT NOT NULL,
        [TotalDetalle] DECIMAL(19,4) NOT NULL,
        CONSTRAINT FK_DetalleVenta_Venta FOREIGN KEY ([VentaID]) REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT FK_DetalleVenta_Producto FOREIGN KEY ([ProductoID]) REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT CHK_DetalleVenta_PrecioUnitario CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT CHK_DetalleVenta_Cantidad CHECK ([Cantidad] >= 0),
        CONSTRAINT CHK_DetalleVenta_TotalDetalle CHECK ([TotalDetalle] >= 0)
    );
    PRINT 'Tabla Detalle_Venta creada.';
END
GO
