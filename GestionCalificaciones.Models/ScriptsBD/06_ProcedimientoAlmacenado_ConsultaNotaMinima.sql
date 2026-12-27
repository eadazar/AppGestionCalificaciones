/* 
   Procedimiento almacenado que ejecuta una consulta SQL que permite obtener los estudiantes que tienen al menos una calificaciòn mayor o igual
   a 5.00, mostrando los datos del estudiante, la materia, el período y la nota.

   Ejemplos de ejecución:
	
	* Ejecutar con la nota mínima predeterminada: EXEC dbo.SP_ConsultarEstudiantesCalificacionMinima;

	* Ejecutar indicando explícitamente la nota mínima: EXEC dbo.SP_ConsultarEstudiantesCalificacionMinima @NotaMinima = 5.00;

*/

USE GestionCalificaciones;
GO

CREATE OR ALTER PROCEDURE dbo.SP_ConsultarEstudiantesCalificacionMinima
    @NotaMinima DECIMAL(4,2) = 5.00
AS
BEGIN
    SET NOCOUNT ON;

    SELECT E.Id AS IdEstudiante, E.Codigo AS CodigoEstudiante, E.Nombres, E.Apellidos, E.FechaNacimiento, E.Sexo,
        M.Id AS IdMateria, M.Codigo AS CodigoMateria, M.Nombre AS NombreMateria, M.Semestre AS SemestreMateria,
        C.Periodo, C.Nota
    FROM dbo.Estudiante E
    INNER JOIN dbo.Calificacion C ON E.Id = C.IdEstudiante
    INNER JOIN dbo.Materia M ON C.IdMateria = M.Id
    WHERE C.Nota >= @NotaMinima
    ORDER BY E.Apellidos, E.Nombres, M.Nombre, C.Periodo;
END;
GO
