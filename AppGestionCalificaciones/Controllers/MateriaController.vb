Imports System.Data.SqlClient
Imports System.Web.Mvc
Imports GestionCalificaciones.Models.GestionCalificaciones.Models
Imports GestionCalificaciones.Services.GestionCalificaciones.Services
Imports GestionCalificaciones.Utilities

Namespace GestionCalificaciones.Controllers
    Public Class MateriaController
        Inherits Controller

        Private ReadOnly _service As New MateriaService()

        Function Index() As ActionResult
            Dim resultados = _service.ConsultarMaterias()
            Return View(resultados)
        End Function

        ' Endpoint JSON para obtener la lista actualizada vía JS
        <HttpGet>
        Function ObtenerMateriasJson() As JsonResult
            Try
                Dim lista = _service.ConsultarMaterias().Select(Function(e) New With {
                    .Id = e.Id,
                    .Codigo = e.Codigo,
                    .Nombre = e.Nombre,
                    .Semestre = e.Semestre
                }).ToList()

                Return Json(New With {.exito = True, .datos = lista}, JsonRequestBehavior.AllowGet)
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "MateriaController.ObtenerMateriasJson")
                Return Json(New With {.exito = False, .mensaje = ex.Message}, JsonRequestBehavior.AllowGet)
            End Try
        End Function

        ' Endpoint POST JSON para insertar materia
        <HttpPost>
        Function Insertar(materia As MateriaModel) As JsonResult
            Try
                ' Validar que el código no venga vacío
                If String.IsNullOrWhiteSpace(materia.Codigo) Then
                    Return Json(New With {.exito = False, .mensaje = "El código de la materia es obligatorio."})
                End If

                ' Normalizar el código para evitar duplicados por espacios o mayúsculas/minúsculas
                Dim codigoLimpio As String = materia.Codigo.Trim()

                ' Consultar registros actuales y verificar si el código ya existe
                Dim listaActual = _service.ConsultarMaterias()
                Dim existeCodigo As Boolean = listaActual.Any(Function(e) e.Codigo.Trim().Equals(codigoLimpio, StringComparison.OrdinalIgnoreCase))

                If existeCodigo Then
                    Return Json(New With {.exito = False, .mensaje = $"El código '{codigoLimpio}' ya se encuentra registrado. Por favor, ingrese uno diferente."})
                End If

                ' Guardar con el código limpio
                materia.Codigo = codigoLimpio
                _service.InsertarMateria(materia)

                Return Json(New With {.exito = True, .mensaje = "Materia registrada correctamente."})
            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "MateriaService.InsertarMateria")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "MateriaController.Insertar")
                Return Json(New With {.exito = False, .mensaje = "Error al registrar: " & ex.Message})
            End Try
        End Function

        ' Endpoint POST JSON para actualizar materia
        <HttpPost>
        Function Actualizar(materia As MateriaModel) As JsonResult
            Try
                ' Validar que el Id sea válido y el código no venga vacío
                If materia.Id <= 0 Then
                    Return Json(New With {.exito = False, .mensaje = "Identificador de la materia no válido."})
                End If

                If String.IsNullOrWhiteSpace(materia.Codigo) Then
                    Return Json(New With {.exito = False, .mensaje = "El código de la materia es obligatorio."})
                End If

                ' Normalizar el código
                Dim codigoLimpio As String = materia.Codigo.Trim()

                ' Verificar si otro registro (diferente Id) ya posee ese código
                Dim listaActual = _service.ConsultarMaterias()
                Dim existeCodigo As Boolean = listaActual.Any(Function(e) e.Id <> materia.Id AndAlso e.Codigo.Trim().Equals(codigoLimpio, StringComparison.OrdinalIgnoreCase))

                If existeCodigo Then
                    Return Json(New With {.exito = False, .mensaje = $"El código '{codigoLimpio}' ya pertenece a otra materia registrada. Por favor, ingrese uno diferente."})
                End If

                ' Actualizar con el código limpio
                materia.Codigo = codigoLimpio
                _service.ActualizarMateria(materia)

                Return Json(New With {.exito = True, .mensaje = "Materia actualizada correctamente."})
            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "MateriaService.ActualizarMateria")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "MateriaController.Actualizar")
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
                _service.EliminarMateria(id, confirmarCascada)

                Return Json(New With {.exito = True, .mensaje = "Materia eliminada correctamente."})
            Catch sqlEx As SqlException
                LoggerUtility.RegistrarError(sqlEx, "MateriaService.EliminarMateria")
                Return Json(New With {.exito = False, .mensaje = "Error de base de datos: " & sqlEx.Message})
            Catch ex As Exception
                LoggerUtility.RegistrarError(ex, "MateriaController.Eliminar")
                Return Json(New With {.exito = False, .requiereConfirmacion = False, .mensaje = "Error al eliminar el registro: " & ex.Message})
            End Try
        End Function

    End Class
End Namespace