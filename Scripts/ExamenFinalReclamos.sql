
IF DB_ID(N'ReclamosBD') IS NULL
BEGIN
    CREATE DATABASE [ReclamosBD];
END
GO

USE [ReclamosBD];
GO

-- Historial de Migraciones EF Core
IF OBJECT_ID(N'[__EFMigrationsHistory]', N'U') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] NVARCHAR(150) NOT NULL,
        [ProductVersion] NVARCHAR(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END
GO


IF OBJECT_ID(N'[CategoriasReclamos]', N'U') IS NULL
BEGIN
    CREATE TABLE CategoriasReclamos (
        [CategoriaID] INT IDENTITY(1,1) NOT NULL,
        [Nombre] VARCHAR(100) NOT NULL,
        [Descripcion] VARCHAR(100) NOT NULL,
        [Estado] BIT NOT NULL CONSTRAINT [DF_CategoriasReclamos] DEFAULT (1),
        CONSTRAINT [PK_CategoriasReclamos] PRIMARY KEY ([CategoriaID])
    );
END
GO

IF OBJECT_ID(N'[EstadosReclamos]', N'U') IS NULL
BEGIN
    CREATE TABLE EstadosReclamos (
        [EstadoID] INT IDENTITY(1,1) NOT NULL,
        [Descripcion] VARCHAR(100) NOT NULL,
        CONSTRAINT [PK_EstadosReclamos] PRIMARY KEY ([EstadoID])
    );
END
GO

IF OBJECT_ID(N'[Reclamos]', N'U') IS NULL
BEGIN
    CREATE TABLE Reclamos (
        [ReclamoID] INT IDENTITY(1,1) NOT NULL,
        [NumeroReclamo] VARCHAR(30) NOT NULL,
        [NombreSolicitante] VARCHAR(150) NOT NULL,
        [Documento] VARCHAR(30) NOT NULL,
        [Asunto] VARCHAR(150) NOT NULL,
        [CategoriaID] INT NOT NULL,
        [Descripcion] VARCHAR(MAX),
        [EstadoID] INT NOT NULL,
        [FechaRegistro] DATETIME NOT NULL,
        CONSTRAINT [PK_Reclamos] PRIMARY KEY ([ReclamoID]),
        CONSTRAINT [FK_Reclamos_CategoriasReclamos_CategoriaID]
            FOREIGN KEY ([CategoriaID]) REFERENCES CategoriasReclamos ([CategoriaID])
            ON DELETE NO ACTION,
        CONSTRAINT [FK_Reclamos_EstadosReclamos_EstadoID]
            FOREIGN KEY ([EstadoID]) REFERENCES EstadosReclamos ([EstadoID])
            ON DELETE NO ACTION,
        CONSTRAINT [UQ_Reclamos_Nombre] UNIQUE ([NumeroReclamo]),
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [CategoriasReclamos])
BEGIN
    SET IDENTITY_INSERT [CategoriasReclamos] ON;
    INSERT INTO [CategoriasReclamos] ([CategoriaID], [Nombre], [Descripcion], [Estado]) VALUES
    (1, 'Urgente', 'Priorizar', 1),
    (2, 'Intermedio', 'Atender en lo posible', 1),
    (3, 'Secundario', 'Despriorizar', 1)
    SET IDENTITY_INSERT [CategoriasReclamos] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [EstadosReclamos])
BEGIN
    SET IDENTITY_INSERT [EstadosReclamos] ON;
    INSERT INTO [EstadosReclamos] ([EstadoID], [Descripcion]) VALUES
    (1, 'Pendiente'),
    (2, 'Resuelto'),
    (3, 'Cancelado')
    SET IDENTITY_INSERT [EstadosReclamos] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261218000000_InitialCreate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218000000_InitialCreate', N'8.0.11');
END
GO
