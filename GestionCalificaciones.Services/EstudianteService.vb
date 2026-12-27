Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports GestionCalificaciones.Models.GestionCalificaciones.Models

Namespace GestionCalificaciones.Services
    Public Class EstudianteService

        Private ReadOnly _cadenaConexion As String = ConfigurationManager.ConnectionStrings("GestionCalificaciones").ConnectionString

        Public Function ConsultarEstudiantes() As List(Of EstudianteModel)
            Dim resultados As New List(Of EstudianteModel)

            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Estudiante_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "CONSULTAR"

                    conexion.Open()
                    Using lector As SqlDataReader = comando.ExecuteReader()
                        While lector.Read()
                            Dim registro As New EstudianteModel With {
                                .Id = Convert.ToInt32(lector("Id")),
                                .Codigo = Convert.ToString(lector("Codigo")),
                                .Nombres = Convert.ToString(lector("Nombres")),
                                .Apellidos = Convert.ToString(lector("Apellidos")),
                                .FechaNacimiento = Convert.ToDateTime(lector("FechaNacimiento")),
                                .Sexo = Convert.ToString(lector("Sexo"))
                            }
                            resultados.Add(registro)
                        End While
                    End Using
                End Using
            End Using

            Return resultados
        End Function

        Public Sub InsertarEstudiante(estudiante As EstudianteModel)
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Estudiante_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure

                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "INSERTAR"
                    comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = estudiante.Codigo
                    comando.Parameters.Add("@Nombres", SqlDbType.VarChar).Value = estudiante.Nombres
                    comando.Parameters.Add("@Apellidos", SqlDbType.VarChar).Value = estudiante.Apellidos
                    comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = estudiante.FechaNacimiento
                    comando.Parameters.Add("@Sexo", SqlDbType.VarChar).Value = estudiante.Sexo

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Sub ActualizarEstudiante(estudiante As EstudianteModel)
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Estudiante_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure

                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "ACTUALIZAR"
                    comando.Parameters.Add("@Id", SqlDbType.Int).Value = estudiante.Id
                    comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = estudiante.Codigo
                    comando.Parameters.Add("@Nombres", SqlDbType.VarChar).Value = estudiante.Nombres
                    comando.Parameters.Add("@Apellidos", SqlDbType.VarChar).Value = estudiante.Apellidos
                    comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = estudiante.FechaNacimiento
                    comando.Parameters.Add("@Sexo", SqlDbType.VarChar).Value = estudiante.Sexo

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        ' Verifica si el estudiante tiene registros en Calificacion
        Public Function TieneCalificacionesAsociadas(idEstudiante As Integer) As Boolean
            Dim cantidad As Integer = 0
            Dim query As String = "SELECT COUNT(1) FROM dbo.Calificacion WHERE IdEstudiante = @IdEstudiante"

            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.Add("@IdEstudiante", SqlDbType.Int).Value = idEstudiante
                    conexion.Open()
                    cantidad = Convert.ToInt32(comando.ExecuteScalar())
                End Using
            End Using

            Return cantidad > 0
        End Function

        ' Elimina el estudiante y, si se solicita, primero elimina sus calificaciones en una transacción
        Public Sub EliminarEstudiante(idEstudiante As Integer, eliminarCalificaciones As Boolean)
            Using conexion As New SqlConnection(_cadenaConexion)
                conexion.Open()
                Using transaccion As SqlTransaction = conexion.BeginTransaction()
                    Try
                        If eliminarCalificaciones Then
                            Dim queryEliminarCalif As String = "DELETE FROM dbo.Calificacion WHERE IdEstudiante = @IdEstudiante"
                            Using cmdCalif As New SqlCommand(queryEliminarCalif, conexion, transaccion)
                                cmdCalif.Parameters.Add("@IdEstudiante", SqlDbType.Int).Value = idEstudiante
                                cmdCalif.ExecuteNonQuery()
                            End Using
                        End If

                        Using cmdEst As New SqlCommand("dbo.SP_Estudiante_CRUD", conexion, transaccion)
                            cmdEst.CommandType = CommandType.StoredProcedure
                            cmdEst.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "ELIMINAR"
                            cmdEst.Parameters.Add("@Id", SqlDbType.Int).Value = idEstudiante
                            cmdEst.ExecuteNonQuery()
                        End Using

                        transaccion.Commit()
                    Catch ex As Exception
                        transaccion.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Sub

    End Class
End Namespace
