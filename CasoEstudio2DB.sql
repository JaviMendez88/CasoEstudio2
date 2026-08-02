CREATE DATABASE CasoEstudio2;
GO

USE CasoEstudio2;
GO

CREATE TABLE Productos(
    IdProducto INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(250),
    Precio DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL DEFAULT(0),
    Disponible BIT NOT NULL DEFAULT(1),
    FechaCreacion DATETIME NOT NULL DEFAULT(GETDATE())
);
GO

CREATE TABLE Ordenes(
    IdOrden INT PRIMARY KEY IDENTITY(1,1),
    FechaOrden DATETIME NOT NULL DEFAULT(GETDATE()),
    Estado VARCHAR(20) NOT NULL DEFAULT('Activa'),
    Total DECIMAL(18,2) NOT NULL DEFAULT(0)
);
GO

CREATE TABLE DetalleOrden(
    IdDetalle INT PRIMARY KEY IDENTITY(1,1),

    IdOrden INT NOT NULL,
    IdProducto INT NOT NULL,

    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    SubTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_DetalleOrden_Ordenes
        FOREIGN KEY(IdOrden)
        REFERENCES Ordenes(IdOrden),

    CONSTRAINT FK_DetalleOrden_Productos
        FOREIGN KEY(IdProducto)
        REFERENCES Productos(IdProducto)
);
GO

