/* 
   Script para la creación de tablas, restricciones, unicidades, dominios (Checks)
   Con validación previa de existencia de objetos
*/

USE GestionCalificaciones;
GO

-- 1. Tabla Estudiante
IF OBJECT_ID(N'dbo.Estudiante', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Estudiante
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Codigo NVARCHAR(10) NOT NULL,
        Nombres NVARCHAR(100) NOT NULL,
        Apellidos NVARCHAR(100) NOT NULL,
        FechaNacimiento DATE NOT NULL,
        Sexo CHAR(1) NOT NULL,

        CONSTRAINT PK_Estudiante PRIMARY KEY (Id),
        CONSTRAINT UQ_Estudiante_Codigo UNIQUE (Codigo),
        CONSTRAINT CK_Estudiante_Sexo CHECK (Sexo IN ('M', 'F', 'O'))
    );
    PRINT 'Tabla dbo.Estudiante creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla dbo.Estudiante ya existe.';
END
GO

-- 2. Tabla Materia
IF OBJECT_ID(N'dbo.Materia', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Materia
    (
        Id INT IDENTITY(1,1) NOT NULL,
        Codigo NVARCHAR(10) NOT NULL,
        Nombre NVARCHAR(100) NOT NULL,
        Semestre NVARCHAR(10) NULL,

        CONSTRAINT PK_Materia PRIMARY KEY (Id),
        CONSTRAINT UQ_Materia_Codigo UNIQUE (Codigo)
    );
    PRINT 'Tabla dbo.Materia creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla dbo.Materia ya existe.';
END
GO

-- 3. Tabla Calificacion (Depende de Estudiante y Materia)
IF OBJECT_ID(N'dbo.Calificacion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Calificacion
    (
        Id INT IDENTITY(1,1) NOT NULL,
        IdEstudiante INT NOT NULL,
        IdMateria INT NOT NULL,
        Periodo NVARCHAR(10) NOT NULL,
        Nota DECIMAL(4,2) NOT NULL,

        CONSTRAINT PK_Calificacion PRIMARY KEY (Id),
        CONSTRAINT UQ_Calificacion_Estudiante_Materia_Periodo UNIQUE (IdEstudiante, IdMateria, Periodo),
        CONSTRAINT FK_Calificacion_Estudiante FOREIGN KEY (IdEstudiante) REFERENCES dbo.Estudiante(Id),
        CONSTRAINT FK_Calificacion_Materia FOREIGN KEY (IdMateria) REFERENCES dbo.Materia(Id)
    );
    PRINT 'Tabla dbo.Calificacion creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla dbo.Calificacion ya existe.';
END
GO
