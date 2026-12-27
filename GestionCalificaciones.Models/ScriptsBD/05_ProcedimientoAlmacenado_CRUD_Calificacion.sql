/* 
   Procedimiento almacenado para ejecutar CRUD de la tabla Calificacion.

   Ejemplos de ejecución:

	* Insertar calificaciones en diferentes periodos: 
							-- Primer periodo
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'INSERTAR',
								@IdEstudiante = 1,
								@IdMateria = 1,
								@Periodo = '2026-1',
								@Nota = 4.50;
							GO

							-- Segundo periodo
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'INSERTAR',
								@IdEstudiante = 1,
								@IdMateria = 1,
								@Periodo = '2026-2',
								@Nota = 3.80;
							GO

							-- Tercer periodo
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'INSERTAR',
								@IdEstudiante = 1,
								@IdMateria = 1,
								@Periodo = '2026-3',
								@Nota = 4.20;
							GO

	* Consultar las calificaciones de un estudiante:
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'CONSULTAR',
								@IdEstudiante = 1;
							GO

	* Consultar las calificaciones de una materia:
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'CONSULTAR',
								@IdMateria = 1;
							GO

	* Consultar las calificaciones de un periodo:
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'CONSULTAR',
								@Periodo = '2026-1';
							GO
	
	* Consultar una calificación específica por estudiante, materia y período:
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'CONSULTAR',
								@IdEstudiante = 1,
								@IdMateria = 1,
								@Periodo = '2026-1';
							GO

	* Actualizar una calificación:
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'ACTUALIZAR',
								@Id = 1,
								@IdEstudiante = 1,
								@IdMateria = 1,
								@Periodo = '2026-1',
								@Nota = 4.90;
							GO

	* Eliminar una calificación:
							EXEC dbo.SP_Calificacion_CRUD
								@Operacion = 'ELIMINAR',
								@Id = 1;
							GO
*/

USE GestionCalificaciones;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Calificacion_CRUD
    @Operacion VARCHAR(10),
    @Id INT = NULL,
    @IdEstudiante INT = NULL,
    @IdMateria INT = NULL,
    @Periodo NVARCHAR(10) = NULL,
    @Nota DECIMAL(4,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        --------------------------------------------------
        -- CONSULTAR
        --------------------------------------------------
        IF @Operacion = 'CONSULTAR'
        BEGIN
            SELECT C.Id, C.IdEstudiante, E.Codigo AS CodigoEstudiante, E.Nombres, E.Apellidos, C.IdMateria, M.Codigo AS CodigoMateria, M.Nombre AS NombreMateria, C.Periodo, C.Nota
            FROM dbo.Calificacion C
            INNER JOIN dbo.Estudiante E ON C.IdEstudiante = E.Id
            INNER JOIN dbo.Materia M ON C.IdMateria = M.Id
            WHERE (@Id IS NULL OR C.Id = @Id) AND (@IdEstudiante IS NULL OR C.IdEstudiante = @IdEstudiante) AND (@IdMateria IS NULL OR C.IdMateria = @IdMateria) AND (@Periodo IS NULL OR C.Periodo = @Periodo)
            ORDER BY C.Id;
        END
        --------------------------------------------------
        -- INSERTAR
        --------------------------------------------------
        ELSE IF @Operacion = 'INSERTAR'
        BEGIN

            IF @IdEstudiante IS NULL OR @IdMateria IS NULL OR @Periodo IS NULL OR @Nota IS NULL
            BEGIN
                THROW 50020,
                    'Debe proporcionar estudiante, materia, periodo y nota.',
                    1;
            END;

            BEGIN TRANSACTION;

            -- Validar unicidad compuesta
            IF EXISTS
            (
                SELECT 1
                FROM dbo.Calificacion WITH (UPDLOCK, HOLDLOCK)
                WHERE IdEstudiante = @IdEstudiante AND IdMateria = @IdMateria AND Periodo = @Periodo
            )
            BEGIN
                THROW 50021,
                    'Ya existe una calificacion para el estudiante, materia y periodo indicados.',
                    1;
            END;

            INSERT INTO dbo.Calificacion (IdEstudiante, IdMateria, Periodo, Nota) VALUES (@IdEstudiante, @IdMateria, @Periodo, @Nota);

            DECLARE @NuevoId INT;

            SET @NuevoId = CONVERT(INT, SCOPE_IDENTITY());

            COMMIT TRANSACTION;

            SELECT @NuevoId AS Id;
        END
        --------------------------------------------------
        -- ACTUALIZAR
        --------------------------------------------------
        ELSE IF @Operacion = 'ACTUALIZAR'
        BEGIN
            IF @Id IS NULL
            BEGIN
                THROW 50022,
                    'Debe indicar el Id de la calificacion.',
                    1;
            END;

            IF @IdEstudiante IS NULL OR @IdMateria IS NULL OR @Periodo IS NULL OR @Nota IS NULL
            BEGIN
                THROW 50023,
                    'Debe proporcionar estudiante, materia, periodo y nota.',
                    1;
            END;

            BEGIN TRANSACTION;

            -- Validar que no exista otra calificacion
            -- con la misma combinacion
            IF EXISTS
            (
                SELECT 1
                FROM dbo.Calificacion WITH (UPDLOCK, HOLDLOCK)
                WHERE IdEstudiante = @IdEstudiante AND IdMateria = @IdMateria AND Periodo = @Periodo AND Id <> @Id
            )
            BEGIN
                THROW 50024,
                    'Ya existe otra calificacion para el estudiante, materia y periodo indicados.',
                    1;
            END;

            UPDATE dbo.Calificacion SET IdEstudiante = @IdEstudiante, IdMateria = @IdMateria, Periodo = @Periodo, Nota = @Nota WHERE Id = @Id;

            IF @@ROWCOUNT = 0
            BEGIN
                THROW 50025,
                    'La calificacion no existe.',
                    1;
            END;

            COMMIT TRANSACTION;
        END
        --------------------------------------------------
        -- ELIMINAR
        --------------------------------------------------
        ELSE IF @Operacion = 'ELIMINAR'
        BEGIN
            IF @Id IS NULL
            BEGIN
                THROW 50026,
                    'Debe indicar el Id de la calificacion.',
                    1;
            END;

            BEGIN TRANSACTION;

            DELETE FROM dbo.Calificacion WHERE Id = @Id;

            IF @@ROWCOUNT = 0
            BEGIN
                THROW 50027,
                    'La calificacion no existe.',
                    1;
            END;

            COMMIT TRANSACTION;
        END
        --------------------------------------------------
        -- OPERACION NO VALIDA
        --------------------------------------------------
        ELSE
        BEGIN
            THROW 50028,
                'Operacion no valida.',
                1;
        END;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH
END;
GO
