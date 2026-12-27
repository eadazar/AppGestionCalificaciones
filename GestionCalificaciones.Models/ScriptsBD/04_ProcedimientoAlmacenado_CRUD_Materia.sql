/* 
   Procedimiento almacenado para ejecutar CRUD de la tabla Materia.

   Ejemplos de ejecución:
	
	* Consultar todas las materias: EXEC dbo.SP_Materia_CRUD @Operacion = 'CONSULTAR';

	* Consultar una materia: EXEC dbo.SP_Materia_CRUD @Operacion = 'CONSULTAR', @Id = 1;

	* Insertar una materia: 
							EXEC dbo.SP_Materia_CRUD
								@Operacion = 'INSERTAR',
								@Codigo = 'MAT001',
								@Nombre = 'Matematicas',
								@Semestre = 'Primero';

	* Actualizar una materia:
							EXEC dbo.SP_Materia_CRUD
								@Operacion = 'ACTUALIZAR',
								@Id = 1,
								@Codigo = 'MAT001',
								@Nombre = 'Matematicas Basicas',
								@Semestre = 'Primero';

	* Eliminar una materia:
							EXEC dbo.SP_Materia_CRUD
								@Operacion = 'ELIMINAR',
								@Id = 1;
*/

USE GestionCalificaciones;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Materia_CRUD
    @Operacion VARCHAR(10),
    @Id INT = NULL,
    @Codigo NVARCHAR(10) = NULL,
    @Nombre NVARCHAR(100) = NULL,
    @Semestre NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF @Operacion = 'CONSULTAR'
        BEGIN
            SELECT Id, Codigo, Nombre, Semestre FROM dbo.Materia WHERE @Id IS NULL OR Id = @Id ORDER BY Id;
        END
        ELSE IF @Operacion = 'INSERTAR'
        BEGIN
            BEGIN TRANSACTION;

            INSERT INTO dbo.Materia (Codigo, Nombre, Semestre) VALUES (@Codigo, @Nombre, @Semestre);

            DECLARE @NuevoId INT = CONVERT(INT, SCOPE_IDENTITY());

            COMMIT TRANSACTION;

            SELECT @NuevoId AS Id;
        END
        ELSE IF @Operacion = 'ACTUALIZAR'
        BEGIN
            IF @Id IS NULL
                THROW 50011, 'Debe indicar el Id de la materia.', 1;

            BEGIN TRANSACTION;

            UPDATE dbo.Materia SET Codigo = @Codigo, Nombre = @Nombre, Semestre = @Semestre WHERE Id = @Id;

            IF @@ROWCOUNT = 0
                THROW 50012, 'La materia no existe.', 1;

            COMMIT TRANSACTION;
        END
        ELSE IF @Operacion = 'ELIMINAR'
        BEGIN
            IF @Id IS NULL
                THROW 50013, 'Debe indicar el Id de la materia.', 1;

            BEGIN TRANSACTION;

            DELETE FROM dbo.Materia WHERE Id = @Id;

            IF @@ROWCOUNT = 0
                THROW 50014, 'La materia no existe.', 1;

            COMMIT TRANSACTION;
        END
        ELSE
        BEGIN
            THROW 50015, 'Operacion no valida.', 1;
        END
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO
