/* 
   Procedimiento almacenado para ejecutar CRUD de la tabla Estudiante.

   Ejemplos de ejecución:
	
	* Consultar todos los estudiantes: EXEC dbo.SP_Estudiante_CRUD @Operacion = 'CONSULTAR';

	* Consultar un estudiante: EXEC dbo.SP_Estudiante_CRUD @Operacion = 'CONSULTAR', @Id = 1;

	* Insertar un estudiante: 
							EXEC dbo.SP_Estudiante_CRUD
								@Operacion = 'INSERTAR',
								@Codigo = 'EST001',
								@Nombres = 'Erwin',
								@Apellidos = 'Daza',
								@FechaNacimiento = '1995-04-15',
								@Sexo = 'M';

	* Actualizar un estudiante:
							EXEC dbo.SP_Estudiante_CRUD
								@Operacion = 'ACTUALIZAR',
								@Id = 1,
								@Codigo = 'EST001',
								@Nombres = 'Daniel Jose',
								@Apellidos = 'Daza',
								@FechaNacimiento = '2005-04-15',
								@Sexo = 'M';

	* Eliminar un estudiante:
							EXEC dbo.SP_Estudiante_CRUD
								@Operacion = 'ELIMINAR',
								@Id = 1;
*/

USE GestionCalificaciones;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Estudiante_CRUD
    @Operacion VARCHAR(10),
    @Id INT = NULL,
    @Codigo NVARCHAR(10) = NULL,
    @Nombres NVARCHAR(100) = NULL,
    @Apellidos NVARCHAR(100) = NULL,
    @FechaNacimiento DATE = NULL,
    @Sexo CHAR(1) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF @Operacion = 'CONSULTAR'
        BEGIN
            SELECT Id, Codigo, Nombres, Apellidos, FechaNacimiento, Sexo FROM dbo.Estudiante WHERE @Id IS NULL OR Id = @Id ORDER BY Id;
        END
        ELSE IF @Operacion = 'INSERTAR'
        BEGIN
            BEGIN TRANSACTION;

            INSERT INTO dbo.Estudiante (Codigo, Nombres, Apellidos, FechaNacimiento, Sexo) VALUES (@Codigo, @Nombres, @Apellidos, @FechaNacimiento, @Sexo);

            DECLARE @NuevoId INT = CONVERT(INT, SCOPE_IDENTITY());

            COMMIT TRANSACTION;

            SELECT @NuevoId AS Id;
        END
        ELSE IF @Operacion = 'ACTUALIZAR'
        BEGIN
            IF @Id IS NULL
                THROW 50001, 'Debe indicar el Id del estudiante.', 1;

            BEGIN TRANSACTION;

            UPDATE dbo.Estudiante SET Codigo = @Codigo, Nombres = @Nombres, Apellidos = @Apellidos, FechaNacimiento = @FechaNacimiento, Sexo = @Sexo WHERE Id = @Id;

            IF @@ROWCOUNT = 0
                THROW 50002, 'El estudiante no existe.', 1;

            COMMIT TRANSACTION;
        END
        ELSE IF @Operacion = 'ELIMINAR'
        BEGIN
            IF @Id IS NULL
                THROW 50003, 'Debe indicar el Id del estudiante.', 1;

            BEGIN TRANSACTION;

            DELETE FROM dbo.Estudiante WHERE Id = @Id;

            IF @@ROWCOUNT = 0
                THROW 50004, 'El estudiante no existe.', 1;

            COMMIT TRANSACTION;
        END
        ELSE
        BEGIN
            THROW 50005, 'Operacion no valida.', 1;
        END
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO
