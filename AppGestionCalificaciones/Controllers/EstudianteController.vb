Imports System.Data.SqlClient
Imports System.Web.Mvc
Imports GestionCalificaciones.Models.GestionCalificaciones.Models
Imports GestionCalificaciones.Services.GestionCalificaciones.Services
Imports GestionCalificaciones.Utilities

Namespace GestionCalificaciones.Controllers
    Public Class EstudianteController
        Inherits Controller

        Private ReadOnly _service As New EstudianteService()

        Function Index() As ActionResult
            Dim resultados = _service.ConsultarEstudiantes()
            Return View(resultados)
        End Function

        ' Endpoint JSON para obtener la lista actualizada vía JS
        <HttpGet>
        Function ObtenerEstudiantesJson() As JsonResult
            Try
                Dim lista = _service.ConsultarEstudiantes().Select(Function(e) New With {
                    .Id = e.Id,
                    .Codigo = e.Codigo,
                    .Nombres = e.Nombres,
                    .Apellidos = e.Apellidos,
                    .FechaNacimiento = e.FechaNacimiento.ToString("yyyy-MM-dd"),
                    .Sexo = e.Sexo
                }).ToList()

                Return Json(New With {.exito = True, .datos = lista}, JsonRequestBehavior.AllowGet)
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "EstudianteController.ObtenerEstudiantesJson")
                Return Json(New With {.exito = False, .mensaje = ex.Message}, JsonRequestBehavior.AllowGet)
            End Try
        End Function

        ' Endpoint POST JSON para insertar estudiante
        <HttpPost>
        Function Insertar(estudiante As EstudianteModel) As JsonResult
            Try
                ' Validar que el código no venga vacío
                If String.IsNullOrWhiteSpace(estudiante.Codigo) Then
                    Return Json(New With {.exito = False, .mensaje = "El código del estudiante es obligatorio."})
                End If

                ' Normalizar el código para evitar duplicados por espacios o mayúsculas/minúsculas
                Dim codigoLimpio As String = estudiante.Codigo.Trim()

                ' Consultar registros actuales y verificar si el código ya existe
                Dim listaActual = _service.ConsultarEstudiantes()
                Dim existeCodigo As Boolean = listaActual.Any(Function(e) e.Codigo.Trim().Equals(codigoLimpio, StringComparison.OrdinalIgnoreCase))

                If existeCodigo Then
                    Return Json(New With {.exito = False, .mensaje = $"El código '{codigoLimpio}' ya se encuentra registrado. Por favor, ingrese uno diferente."})
                End If

                ' Guardar con el código limpio
                estudiante.Codigo = codigoLimpio
                _service.InsertarEstudiante(estudiante)

                Return Json(New With {.exito = True, .mensaje = "Estudiante registrado correctamente."})
            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "EstudianteService.InsertarEstudiante")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "EstudianteController.Insertar")
                Return Json(New With {.exito = False, .mensaje = "Error al registrar: " & ex.Message})
            End Try
        End Function

        ' Endpoint POST JSON para actualizar estudiante
        <HttpPost>
        Function Actualizar(estudiante As EstudianteModel) As JsonResult
            Try
                ' Validar que el Id sea válido y el código no venga vacío
                If estudiante.Id <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Identificador de estudiante no válido."})
                End If

                If String.IsNullOrWhiteSpace(estudiante.Codigo) Then
                    Return Json(New With {.exito = False, .mensaje = "El código del estudiante es obligatorio."})
                End If

                ' Normalizar el código
                Dim codigoLimpio As String = estudiante.Codigo.Trim()

                ' Verificar si otro registro (diferente Id) ya posee ese código
                Dim listaActual = _service.ConsultarEstudiantes()
                Dim existeCodigo As Boolean = listaActual.Any(Function(e) e.Id <> estudiante.Id AndAlso e.Codigo.Trim().Equals(codigoLimpio, StringComparison.OrdinalIgnoreCase))

                If existeCodigo Then
                    Return Json(New With {.exito = False, .mensaje = $"El código '{codigoLimpio}' ya pertenece a otro estudiante registrado. Por favor, ingrese uno diferente."})
                End If

                ' Actualizar con el código limpio
                estudiante.Codigo = codigoLimpio
                _service.ActualizarEstudiante(estudiante)

                Return Json(New With {.exito = True, .mensaje = "Estudiante actualizado correctamente."})
            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "EstudianteService.ActualizarEstudiante")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "EstudianteController.Actualizar")
                Return Json(New With {.exito = False, .mensaje = "Error al actualizar: " & ex.Message})
            End Try
        End Function

        <HttpPost>
        Function Eliminar(id As Integer, Optional confirmarCascada As Boolean = False) As JsonResult
            Try
                ' Si aún no se ha confirmado la eliminación de calificaciones, verificamos si existen
                If Not confirmarCascada Then
                    If _service.TieneCalificacionesAsociadas(id) Then
                        Return Json(New With {.exito = False, .requiereConfirmacion = True})
                    End If
                End If

                ' Si no tiene calificaciones o ya se aceptó eliminarlas, ejecutamos el borrado
                _service.EliminarEstudiante(id, confirmarCascada)

                Return Json(New With {.exito = True, .mensaje = "Estudiante eliminado correctamente."})
            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "EstudianteService.EliminarEstudiante")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "EstudianteController.Eliminar")
                Return Json(New With {.exito = False, .requiereConfirmacion = False, .mensaje = "Error al eliminar el registro: " & ex.Message})
            End Try
        End Function

    End Class
End Namespace