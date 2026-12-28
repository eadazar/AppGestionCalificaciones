Imports System.Configuration

Public Class ConexionBD

    ' Constructor privado para evitar que se instancie la clase
    Private Sub New()
    End Sub

    ' Propiedad compartida que lee la cadena de conexión del Web.config
    Public Shared ReadOnly Property CadenaConexion As String
        Get
            Dim config = ConfigurationManager.ConnectionStrings("GestionCalificaciones")
            If config Is Nothing OrElse String.IsNullOrWhiteSpace(config.ConnectionString) Then
                Throw New ConfigurationErrorsException("No se encontró la cadena de conexión 'GestionCalificaciones' en el archivo Web.config.")
            End If
            Return config.ConnectionString
        End Get
    End Property

End Class
