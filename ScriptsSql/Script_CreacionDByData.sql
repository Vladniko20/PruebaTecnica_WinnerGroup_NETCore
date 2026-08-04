


-- CREACIÓN DE LA BASE DE DATOS


IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ReservasDB')
BEGIN
    CREATE DATABASE ReservasDB;
END
GO

USE ReservasDB;
GO


-- CREACIÓN DE TABLAS

--- TABLA DE EVENTOS
CREATE TABLE Eventos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(1000) NULL,
    Fecha DATETIME NOT NULL,
    Ubicacion NVARCHAR(200) NULL,
    EntradasDisponibles INT NOT NULL DEFAULT 0,
    Precio DECIMAL(10,2) NOT NULL DEFAULT 0,
    Categoria NVARCHAR(100) NULL,
    Estado NVARCHAR(50) NOT NULL DEFAULT 'Activo',
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
);
GO

--- TABLA DE USUARIOS
CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Telefono NVARCHAR(20) NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    Estado NVARCHAR(50) NOT NULL DEFAULT 'Activo'
);
GO

-- TABLA DE RESERVAS
CREATE TABLE Reservas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EventoId INT NOT NULL,
    UsuarioId INT NOT NULL,
    CantidadEntradas INT NOT NULL,
    PrecioTotal DECIMAL(10,2) NOT NULL,
    FechaReserva DATETIME NOT NULL DEFAULT GETDATE(),
    Estado NVARCHAR(50) NOT NULL DEFAULT 'Confirmada',
    FechaVencimiento DATETIME NULL,
    CodigoConfirmacion NVARCHAR(50) NULL,
    FOREIGN KEY (EventoId) REFERENCES Eventos(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);
GO

-- Índices
CREATE INDEX IX_Reservas_EventoId ON Reservas(EventoId);
CREATE INDEX IX_Reservas_UsuarioId ON Reservas(UsuarioId);
CREATE INDEX IX_Eventos_Fecha ON Eventos(Fecha);
GO

-- Datos de pruebas

INSERT INTO Eventos (Nombre, Descripcion, Fecha, Ubicacion, EntradasDisponibles, Precio, Categoria)
VALUES 
('Concierto de Rock', 'Gran concierto de rock con bandas internacionales', DATEADD(DAY, 30, GETDATE()), 'Estadio Nacional', 300, 180000, 'Música'),
('Teatro Musical', 'Clásico musical en el teatro principal', DATEADD(DAY, 45, GETDATE()), 'Teatro Municipal', 100, 45500, 'Teatro'),
('Conferencia Tecnológica', 'Conferencia sobre las últimas tendencias en tecnología', DATEADD(DAY, 15, GETDATE()), 'Centro de Convenciones', 500, 150000, 'Conferencia'),
('Liga de Fútbol', 'Partido de fútbol entre Independiente Santa Fe y Millonarios.', '2026-03-09 15:30:00', 'Estadio Nemesio Camacho El Campín', 3000, 120000, 'Deporte', 'Activo', GETDATE());
GO

INSERT INTO Usuarios (Nombre, Email, Telefono)
VALUES 
('Juan Pérez', 'juan.perez@email.com', '555-1234'),
('María García', 'maria.garcia@email.com', '555-5678'),
('Carlos Rodríguez', 'carlos.rodriguez@email.com', '555-9012');
GO