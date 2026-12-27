Imports System.Web.Mvc
Imports GestionCalificaciones.Models.GestionCalificaciones.Models
Imports GestionCalificaciones.Services.GestionCalificaciones.Services

Namespace GestionCalificaciones.Controllers
    Public Class ConsultaController
        Inherits Controller

        Private ReadOnly _service As New ConsultaService()

        Function Index() As ActionResult
            Dim resultados = _service.ConsultarCalificacionesMinimas(5D)

            Return View(resultados)
        End Function

    End Class
End Namespace