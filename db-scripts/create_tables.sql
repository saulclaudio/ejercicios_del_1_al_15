-- Script para la creación de tablas del sistema FoodCampus
-- Base de Datos: SQL Server

CREATE TABLE Restaurante (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(100) NULL,
    HorarioApertura TIME NULL,
    HorarioCierre TIME NULL
);

CREATE TABLE Pedido (
    IdPedido INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL, -- Relación con la tabla de Usuarios
    FechaHora DATETIME NOT NULL DEFAULT GETDATE(),
    CostoEnvio DECIMAL(10, 2) NOT NULL,
    CONSTRAINT CK_Pedido_CostoEnvio CHECK (CostoEnvio >= 0)
);

CREATE TABLE DetallePedido (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdPedido INT NOT NULL,
    IdPlatillo INT NOT NULL, -- Relación con la tabla de Platillos
    Cantidad INT NOT NULL,
    Subtotal DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_DetallePedido_Pedido FOREIGN KEY (IdPedido) REFERENCES Pedido(IdPedido),
    CONSTRAINT CK_DetallePedido_Cantidad CHECK (Cantidad > 0)
);

CREATE TABLE Platillo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RestauranteId INT NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL,
    Ingredientes NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Platillo_Restaurante FOREIGN KEY (RestauranteId) REFERENCES Restaurante(Id)
);
