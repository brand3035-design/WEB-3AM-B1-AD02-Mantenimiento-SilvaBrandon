/* =====================================================================
   AD02 - CRUD de mantenimientos de vehículos
   Instituto Superior Tecnológico Cordillera - Programación Web 1
   Proyecto: AutoControl 360
   Script: creación de base de datos, tablas, relaciones y datos iniciales
   Motor: SQL Server Express (Autenticación de Windows, sin credenciales)
   ===================================================================== */

-- 1. Crear la base de datos (solo si no existe)
IF DB_ID(N'AutoControl360DB') IS NULL
BEGIN
    CREATE DATABASE AutoControl360DB;
END
GO

USE AutoControl360DB;
GO

-- 2. Eliminar tablas si ya existen (orden inverso por las claves foráneas)
IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NOT NULL DROP TABLE dbo.Mantenimientos;
IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NOT NULL DROP TABLE dbo.TiposMantenimiento;
IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NOT NULL DROP TABLE dbo.Vehiculos;
GO

-- 3. Tabla Vehiculos
CREATE TABLE dbo.Vehiculos
(
    Id          INT IDENTITY(1,1) NOT NULL,
    Placa       VARCHAR(10)  NOT NULL,
    Marca       VARCHAR(50)  NOT NULL,
    Modelo      VARCHAR(50)  NOT NULL,
    Anio        INT          NOT NULL,
    Kilometraje INT          NOT NULL CONSTRAINT DF_Vehiculos_Kilometraje DEFAULT (0),

    CONSTRAINT PK_Vehiculos PRIMARY KEY (Id),
    CONSTRAINT UQ_Vehiculos_Placa UNIQUE (Placa),
    CONSTRAINT CK_Vehiculos_Anio CHECK (Anio BETWEEN 1950 AND 2100),
    CONSTRAINT CK_Vehiculos_Kilometraje CHECK (Kilometraje >= 0)
);
GO

-- 4. Tabla TiposMantenimiento (catálogo)
CREATE TABLE dbo.TiposMantenimiento
(
    Id          INT IDENTITY(1,1) NOT NULL,
    Nombre      VARCHAR(60)  NOT NULL,
    Descripcion VARCHAR(250) NULL,

    CONSTRAINT PK_TiposMantenimiento PRIMARY KEY (Id),
    CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE (Nombre)
);
GO

-- 5. Tabla Mantenimientos (relación 1:N con Vehiculos y con TiposMantenimiento)
CREATE TABLE dbo.Mantenimientos
(
    Id                   INT IDENTITY(1,1) NOT NULL,
    IdVehiculo           INT          NOT NULL,
    IdTipoMantenimiento  INT          NOT NULL,
    Fecha                DATE         NOT NULL,
    Hora                 TIME(0)      NOT NULL,
    Kilometraje          INT          NOT NULL,
    Estado               VARCHAR(20)  NOT NULL CONSTRAINT DF_Mantenimientos_Estado DEFAULT ('Pendiente'),
    Observaciones        VARCHAR(500) NULL,

    CONSTRAINT PK_Mantenimientos PRIMARY KEY (Id),
    CONSTRAINT FK_Mantenimientos_Vehiculos
        FOREIGN KEY (IdVehiculo) REFERENCES dbo.Vehiculos (Id),
    CONSTRAINT FK_Mantenimientos_TiposMantenimiento
        FOREIGN KEY (IdTipoMantenimiento) REFERENCES dbo.TiposMantenimiento (Id),
    CONSTRAINT CK_Mantenimientos_Kilometraje CHECK (Kilometraje >= 0),
    CONSTRAINT CK_Mantenimientos_Estado
        CHECK (Estado IN ('Pendiente', 'En proceso', 'Finalizado', 'Cancelado'))
);
GO

-- 6. Datos iniciales: vehículos (mínimo 5)
INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
('PBA-1234', 'Chevrolet', 'Aveo Family', 2015,  98500),
('PCD-5678', 'Kia',       'Rio',         2019,  45200),
('PDF-9012', 'Toyota',    'Hilux',       2021,  60300),
('PGH-3456', 'Hyundai',   'Tucson',      2020,  52800),
('PJK-7890', 'Nissan',    'Sentra',      2018,  77150),
('PLM-2468', 'Mazda',     'CX-5',        2022,  23400);
GO

-- 7. Datos iniciales: tipos de mantenimiento (mínimo 5)
INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES
('Cambio de aceite',       'Cambio de aceite de motor y filtro de aceite.'),
('Revisión de frenos',     'Inspección y cambio de pastillas, discos o líquido de frenos.'),
('Alineación y balanceo',  'Alineación de dirección y balanceo de neumáticos.'),
('ABC de motor',           'Limpieza de inyectores, cambio de bujías y filtros.'),
('Cambio de neumáticos',   'Reemplazo de llantas desgastadas.'),
('Revisión eléctrica',     'Diagnóstico de batería, alternador y sistema eléctrico.');
GO

-- 8. Datos de ejemplo: algunos mantenimientos
INSERT INTO dbo.Mantenimientos (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones) VALUES
(1, 1, '2026-11-20', '08:30', 98000, 'Finalizado', 'Aceite 20W-50 sintético.'),
(2, 2, '2026-12-02', '10:00', 45200, 'En proceso', 'Ruido al frenar en la rueda delantera izquierda.'),
(3, 3, '2026-12-08', '14:15', 60300, 'Pendiente',  NULL);
GO

-- 9. Consulta de verificación (listado con nombres y placas, no solo IDs)
SELECT m.Id, v.Placa, t.Nombre AS TipoMantenimiento, m.Fecha, m.Hora,
       m.Kilometraje, m.Estado, m.Observaciones
FROM dbo.Mantenimientos m
INNER JOIN dbo.Vehiculos v          ON v.Id = m.IdVehiculo
INNER JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento
ORDER BY m.Fecha DESC, m.Hora DESC;
GO
