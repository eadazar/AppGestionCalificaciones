Imports System.IO
Imports System.Text

Public Class LoggerUtility
    ' Objeto para bloquear el hilo y evitar conflictos de escritura simultánea en el archivo
    Private Shared ReadOnly _lockObject As New Object()

    ''' <summary>
    ''' Registra los detalles de una excepción en un archivo de texto diario dentro de App_Data/Logs.
    ''' </summary>
    ''' <param name="ex">La excepción capturada.</param>
    ''' <param name="origen">Nombre de la clase o método donde ocurrió (ej. EstudianteService.ObtenerPorId).</param>
    Public Shared Sub RegistrarError(ByVal ex As Exception, Optional ByVal origen As String = "")
        Try
            SyncLock _lockObject
                ' Obtiene la ruta física raíz del proyecto web y apunta a App_Data\Logs
                Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
                Dim logDirectory As String = Path.Combine(baseDir, "App_Data", "Logs")

                ' Crea la carpeta Logs si no existe
                If Not Directory.Exists(logDirectory) Then
                    Directory.CreateDirectory(logDirectory)
                End If

                ' Archivo diario: ErrorLog_2026-12-27.txt
                Dim fileName As String = $"ErrorLog_{DateTime.Now:yyyy-MM-dd}.txt"
                Dim filePath As String = Path.Combine(logDirectory, fileName)

                ' Construir el mensaje detallado
                Dim sb As New StringBuilder()
                sb.AppendLine("=================================================================")
                sb.AppendLine($"FECHA Y HORA : {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
                If Not String.IsNullOrWhiteSpace(origen) Then
                    sb.AppendLine($"ORIGEN       : {origen}")
                End If
                sb.AppendLine($"TIPO ERROR   : {ex.GetType().FullName}")
                sb.AppendLine($"MENSAJE      : {ex.Message}")

                ' Si hay una excepción interna (muy común en errores de SQL Server / ADO.NET)
                If ex.InnerException IsNot Nothing Then
                    sb.AppendLine($"INNER ERROR  : {ex.InnerException.Message}")
                End If

                sb.AppendLine("STACK TRACE  :")
                sb.AppendLine(ex.StackTrace)
                sb.AppendLine("=================================================================")
                sb.AppendLine()

                ' Escribir al final del archivo con codificación UTF-8
                File.AppendAllText(filePath, sb.ToString(), Encoding.UTF8)
            End SyncLock
        Catch
            ' Se silencia cualquier fallo del logger para no ocultar la excepción original de la aplicación
        End Try
    End Sub
End Class
