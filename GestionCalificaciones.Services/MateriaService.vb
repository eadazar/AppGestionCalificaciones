Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports GestionCalificaciones.Models.GestionCalificaciones.Models

Namespace GestionCalificaciones.Services
    Public Class MateriaService

        Private ReadOnly _cadenaConexion As String = ConfigurationManager.ConnectionStrings("GestionCalificaciones").ConnectionString

        Public Function ConsultarMaterias() As List(Of MateriaModel)
            Dim resultados As New List(Of MateriaModel)

            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Materia_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "CONSULTAR"

                    conexion.Open()
                    Using lector As SqlDataReader = comando.ExecuteReader()
                        While lector.Read()
                            Dim registro As New MateriaModel With {
                            .Id = Convert.ToInt32(lector("Id")),
                            .Codigo = Convert.ToString(lector("Codigo")),
                            .Nombre = Convert.ToString(lector("Nombre")),
                            .Semestre = If(IsDBNull(lector("Semestre")), "", Convert.ToString(lector("Semestre")))
                        }
                            resultados.Add(registro)
                        End While
                    End Using
                End Using
            End Using

            Return resultados
        End Function

        Public Sub InsertarMateria(materia As MateriaModel)
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Materia_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure

                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "INSERTAR"
                    comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = materia.Codigo
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = materia.Nombre
                    comando.Parameters.Add("@Semestre", SqlDbType.VarChar).Value = materia.Semestre

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Sub ActualizarMateria(materia As MateriaModel)
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Materia_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure

                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "ACTUALIZAR"
                    comando.Parameters.Add("@Id", SqlDbType.Int).Value = materia.Id
                    comando.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = materia.Codigo
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = materia.Nombre
                    comando.Parameters.Add("@Semestre", SqlDbType.VarChar).Value = materia.Semestre

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        ' Verifica si la materia tiene registros en Calificacion
        Public Function TieneCalificacionesAsociadas(idMateria As Integer) As Boolean
            Dim cantidad As Integer = 0
            Dim query As String = "SELECT COUNT(1) FROM dbo.Calificacion WHERE IdMateria = @IdMateria"

            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand(query, conexion)
                    comando.Parameters.Add("@IdMateria", SqlDbType.Int).Value = idMateria
                    conexion.Open()
                    cantidad = Convert.ToInt32(comando.ExecuteScalar())
                End Using
            End Using

            Return cantidad > 0
        End Function

        ' Elimina la materia y, si se solicita, primero elimina sus calificaciones en una transacción
        Public Sub EliminarMateria(idMateria As Integer, eliminarCalificaciones As Boolean)
            Using conexion As New SqlConnection(_cadenaConexion)
                conexion.Open()
                Using transaccion As SqlTransaction = conexion.BeginTransaction()
                    Try
                        If eliminarCalificaciones Then
                            Dim queryEliminarCalif As String = "DELETE FROM dbo.Calificacion WHERE IdMateria = @IdMateria"
                            Using cmdCalif As New SqlCommand(queryEliminarCalif, conexion, transaccion)
                                cmdCalif.Parameters.Add("@IdMateria", SqlDbType.Int).Value = idMateria
                                cmdCalif.ExecuteNonQuery()
                            End Using
                        End If

                        Using cmdMat As New SqlCommand("dbo.SP_Materia_CRUD", conexion, transaccion)
                            cmdMat.CommandType = CommandType.StoredProcedure
                            cmdMat.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "ELIMINAR"
                            cmdMat.Parameters.Add("@Id", SqlDbType.Int).Value = idMateria
                            cmdMat.ExecuteNonQuery()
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
