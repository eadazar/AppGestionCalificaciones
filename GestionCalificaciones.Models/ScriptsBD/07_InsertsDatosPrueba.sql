USE GestionCalificaciones;
GO

-- 1. Inserción de registros en Estudiante
IF OBJECT_ID(N'dbo.Estudiante', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.Estudiante (Codigo, Nombres, Apellidos, FechaNacimiento, Sexo)
    SELECT v.Codigo, v.Nombres, v.Apellidos, v.FechaNacimiento, v.Sexo
    FROM (VALUES 
        ('EST001', 'Carlos Andres', 'Gomez Perez', '2004-03-15', 'M'),
        ('EST002', 'Maria Fernanda', 'Rodriguez Silva', '2005-07-22', 'F'),
        ('EST003', 'Juan Sebastian', 'Martinez Lopez', '2003-11-08', 'M'),
        ('EST004', 'Laura Sofia', 'Hernandez Ruiz', '2004-01-30', 'F'),
        ('EST005', 'Andres Felipe', 'Garcia Torres', '2005-05-12', 'M'),
        ('EST006', 'Valentina', 'Diaz Moreno', '2004-09-18', 'F'),
        ('EST007', 'Santiago', 'Munoz Castro', '2003-12-03', 'M'),
        ('EST008', 'Camila Andrea', 'Rojas Vargas', '2005-02-27', 'F'),
        ('EST009', 'Daniel Esteban', 'Ortiz Mendoza', '2004-06-14', 'O'),
        ('EST010', 'Natalia', 'Sanchez Jimenez', '2003-08-25', 'F')
    ) AS v(Codigo, Nombres, Apellidos, FechaNacimiento, Sexo)
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Estudiante e WHERE e.Codigo = v.Codigo
    );

    PRINT 'Registros procesados en dbo.Estudiante.';
END
ELSE
BEGIN
    PRINT 'Advertencia: La tabla dbo.Estudiante no existe. No se realizaron inserciones.';
END
GO

-- 2. Inserción de registros en Materia
IF OBJECT_ID(N'dbo.Materia', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.Materia (Codigo, Nombre, Semestre)
    SELECT v.Codigo, v.Nombre, v.Semestre
    FROM (VALUES 
        ('MAT101', 'Calculo Diferencial', 'Primero'),
        ('PRG102', 'Programacion Orientada a Objetos', 'Segundo'),
        ('BDD201', 'Bases de Datos Relacionales', 'Cuarto'),
        ('ING101', 'Ingles Tecnico I', 'Primero'),
        ('FIS101', 'Fisica Mecanica', 'Tercero'),
        ('EST202', 'Estadistica y Probabilidad', NULL)
    ) AS v(Codigo, Nombre, Semestre)
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Materia m WHERE m.Codigo = v.Codigo
    );

    PRINT 'Registros procesados en dbo.Materia.';
END
ELSE
BEGIN
    PRINT 'Advertencia: La tabla dbo.Materia no existe. No se realizaron inserciones.';
END
GO

-- 3. Inserción de registros en Calificacion (Valida que existan las 3 tablas involucradas)
IF OBJECT_ID(N'dbo.Calificacion', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Estudiante', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Materia', N'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.Calificacion (IdEstudiante, IdMateria, Periodo, Nota)
    SELECT e.Id, m.Id, v.Periodo, v.Nota
    FROM (VALUES 
        ('EST001', 'MAT101', '2026-1', 4.50),
        ('EST001', 'PRG102', '2026-1', 6.80),
        ('EST002', 'MAT101', '2026-1', 8.90),
        ('EST002', 'BDD201', '2026-1', 4.25),
        ('EST003', 'PRG102', '2026-1', 3.50),
        ('EST003', 'ING101', '2026-1', 9.70),
        ('EST004', 'BDD201', '2026-1', 5.00),
        ('EST004', 'FIS101', '2026-1', 3.80),
        ('EST005', 'MAT101', '2026-1', 2.95),
        ('EST006', 'EST202', '2026-1', 4.10),
        ('EST007', 'PRG102', '2026-1', 5.40),
        ('EST008', 'ING101', '2026-1', 3.75),
        ('EST009', 'FIS101', '2026-1', 7.60),
        ('EST010', 'EST202', '2026-1', 4.90),
        ('EST001', 'MAT101', '2026-2', 6.75)
    ) AS v(CodigoEstudiante, CodigoMateria, Periodo, Nota)
    INNER JOIN dbo.Estudiante e ON e.Codigo = v.CodigoEstudiante
    INNER JOIN dbo.Materia m ON m.Codigo = v.CodigoMateria
    WHERE NOT EXISTS (
        SELECT 1 
        FROM dbo.Calificacion c 
        WHERE c.IdEstudiante = e.Id 
          AND c.IdMateria = m.Id 
          AND c.Periodo = v.Periodo
    );

    PRINT 'Registros procesados en dbo.Calificacion.';
END
ELSE
BEGIN
    PRINT 'Advertencia: Falta una o más tablas requeridas (Calificacion, Estudiante o Materia). No se realizaron inserciones.';
END
GO
