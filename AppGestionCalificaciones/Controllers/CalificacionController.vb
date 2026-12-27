Imports System.Data.SqlClient
Imports System.Web.Mvc
Imports GestionCalificaciones.Models.GestionCalificaciones.Models
Imports GestionCalificaciones.Services.GestionCalificaciones.Services
Imports GestionCalificaciones.Utilities

Namespace GestionCalificaciones.Controllers
    Public Class CalificacionController
        Inherits Controller

        Private ReadOnly _service As New CalificacionService()
        Private ReadOnly _estudianteService As New EstudianteService()
        Private ReadOnly _materiaService As New MateriaService()

        Function Index() As ActionResult
            Dim resultados = _service.ConsultarCalificaciones()
            Return View(resultados)
        End Function

        ' Endpoint JSON para obtener la lista actualizada vía JS
        <HttpGet>
        Function ObtenerCalificacionesJson() As JsonResult
            Try
                Dim lista = _service.ConsultarCalificaciones().Select(Function(e) New With {
                    .Id = e.Id,
                    .IdEstudiante = e.IdEstudiante,
                    .CodigoEstudiante = e.CodigoEstudiante,
                    .Nombres = e.Nombres,
                    .Apellidos = e.Apellidos,
                    .IdMateria = e.IdMateria,
                    .CodigoMateria = e.CodigoMateria,
                    .NombreMateria = e.NombreMateria,
                    .Periodo = e.Periodo,
                    .Nota = e.Nota
                }).ToList()

                Return Json(New With {.exito = True, .datos = lista}, JsonRequestBehavior.AllowGet)
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "CalificacionController.ObtenerCalificacionesJson")
                Return Json(New With {.exito = False, .mensaje = ex.Message}, JsonRequestBehavior.AllowGet)
            End Try
        End Function

        <HttpPost>
        Public Function CrearCalificacion(ByVal modelo As CalificacionModel) As JsonResult
            Try
                If modelo Is Nothing Then
                    Return Json(New With {.exito = False, .mensaje = "No se recibieron datos del formulario."})
                End If

                If modelo.IdEstudiante <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Debe buscar y seleccionar un estudiante válido."})
                End If

                If modelo.IdMateria <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Debe buscar y seleccionar una materia válida."})
                End If

                If String.IsNullOrWhiteSpace(modelo.Periodo) OrElse modelo.Periodo.Trim().Length > 10 Then
                    Return Json(New With {.exito = False, .mensaje = "El periodo es obligatorio y máximo de 10 caracteres (ej. 2026-1)."})
                End If

                If modelo.Nota < 0D OrElse modelo.Nota > 10D Then
                    Return Json(New With {.exito = False, .mensaje = "La nota debe estar entre 0.00 y 10.00."})
                End If

                ' Validación de unicidad: IdEstudiante + IdMateria + Periodo
                If _service.ExisteCalificacion(modelo.IdEstudiante, modelo.IdMateria, modelo.Periodo) Then
                    Return Json(New With {.exito = False, .mensaje = "Ya existe una calificación registrada para este estudiante, materia y periodo."})
                End If

                _service.InsertarCalificacion(modelo)

                Return Json(New With {.exito = True, .mensaje = "Calificación registrada exitosamente."})

            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "CalificacionService.CrearCalificacion")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "CalificacionController.CrearCalificacion")
                Return Json(New With {.exito = False, .mensaje = "Error inesperado: " & ex.Message})
            End Try
        End Function

        <HttpPost>
        Public Function EditarCalificacion(ByVal modelo As CalificacionModel) As JsonResult
            Try
                If modelo Is Nothing OrElse modelo.Id <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Identificador de calificación no válido para edición."})
                End If

                If modelo.IdEstudiante <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Debe buscar y seleccionar un estudiante válido."})
                End If

                If modelo.IdMateria <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Debe buscar y seleccionar una materia válida."})
                End If

                If String.IsNullOrWhiteSpace(modelo.Periodo) OrElse modelo.Periodo.Trim().Length > 10 Then
                    Return Json(New With {.exito = False, .mensaje = "El periodo es obligatorio y máximo de 10 caracteres (ej. 2026-1)."})
                End If

                If modelo.Nota < 0D OrElse modelo.Nota > 10D Then
                    Return Json(New With {.exito = False, .mensaje = "La nota debe estar entre 0.00 y 10.00."})
                End If

                ' Validación de unicidad excluyendo el propio registro (modelo.Id)
                If _service.ExisteCalificacion(modelo.IdEstudiante, modelo.IdMateria, modelo.Periodo, modelo.Id) Then
                    Return Json(New With {.exito = False, .mensaje = "Ya existe otra calificación registrada para este estudiante, materia y periodo."})
                End If

                _service.ActualizarCalificacion(modelo)

                Return Json(New With {.exito = True, .mensaje = "Calificación actualizada exitosamente."})

            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "CalificacionService.EditarCalificacion")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "CalificacionController.EditarCalificacion")
                Return Json(New With {.exito = False, .mensaje = "Error inesperado: " & ex.Message})
            End Try
        End Function

        <HttpPost>
        Public Function EliminarCalificacion(ByVal id As Integer) As JsonResult
            Try
                If id <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Identificador de calificación no válido para eliminar."})
                End If

                _service.EliminarCalificacion(id)

                Return Json(New With {.exito = True, .mensaje = "Calificación eliminada exitosamente."})

            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "CalificacionService.EliminarCalificacion")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "CalificacionController.EliminarCalificacion")
                Return Json(New With {.exito = False, .mensaje = "Error inesperado: " & ex.Message})
            End Try
        End Function

        <HttpGet>
        Public Function BuscarEstudiantesJson(ByVal termino As String) As JsonResult
            Try
                ' Ajusta el nombre del método si en tu EstudianteService se llama diferente (ej. ObtenerTodos / Listar)
                Dim todos = _estudianteService.ConsultarEstudiantes()
                Dim filtro = If(termino, "").Trim().ToLower()

                Dim coincidencias = todos.Where(Function(e) _
                    (e.Codigo IsNot Nothing AndAlso e.Codigo.ToLower().Contains(filtro)) OrElse
                    (e.Nombres IsNot Nothing AndAlso e.Nombres.ToLower().Contains(filtro)) OrElse
                    (e.Apellidos IsNot Nothing AndAlso e.Apellidos.ToLower().Contains(filtro))
                ).Take(15).Select(Function(e) New With {
                    .Id = e.Id,
                    .Texto = $"{e.Codigo} - {e.Nombres} {e.Apellidos}"
                }).ToList()

                Return Json(New With {.exito = True, .datos = coincidencias}, JsonRequestBehavior.AllowGet)
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "CalificacionController.BuscarEstudiantesJson")
                Return Json(New With {.exito = False, .mensaje = ex.Message}, JsonRequestBehavior.AllowGet)
            End Try
        End Function

        <HttpGet>
        Public Function BuscarMateriasJson(ByVal termino As String) As JsonResult
            Try
                ' Ajusta el nombre del método si en tu MateriaService se llama diferente (ej. ObtenerTodas / Listar)
                Dim todas = _materiaService.ConsultarMaterias()
                Dim filtro = If(termino, "").Trim().ToLower()

                Dim coincidencias = todas.Where(Function(m) _
                    (m.Codigo IsNot Nothing AndAlso m.Codigo.ToLower().Contains(filtro)) OrElse
                    (m.Nombre IsNot Nothing AndAlso m.Nombre.ToLower().Contains(filtro))
                ).Take(15).Select(Function(m) New With {
                    .Id = m.Id,
                    .Texto = $"{m.Codigo} - {m.Nombre}"
                }).ToList()

                Return Json(New With {.exito = True, .datos = coincidencias}, JsonRequestBehavior.AllowGet)
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "CalificacionController.BuscarMateriasJson")
                Return Json(New With {.exito = False, .mensaje = ex.Message}, JsonRequestBehavior.AllowGet)
            End Try
        End Function

    End Class
End Namespace