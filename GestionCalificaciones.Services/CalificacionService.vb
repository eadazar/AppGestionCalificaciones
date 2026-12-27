Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports GestionCalificaciones.Models.GestionCalificaciones.Models

Namespace GestionCalificaciones.Services
    Public Class CalificacionService

        Private ReadOnly _cadenaConexion As String = ConfigurationManager.ConnectionStrings("GestionCalificaciones").ConnectionString

        Public Function ConsultarCalificaciones() As List(Of CalificacionModel)
            Dim resultados As New List(Of CalificacionModel)

            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Calificacion_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar).Value = "CONSULTAR"

                    conexion.Open()
                    Using lector As SqlDataReader = comando.ExecuteReader()
                        While lector.Read()
                            Dim registro As New CalificacionModel With {
                            .Id = Convert.ToInt32(lector("Id")),
                            .IdEstudiante = Convert.ToInt32(lector("IdEstudiante")),
                            .CodigoEstudiante = Convert.ToString(lector("CodigoEstudiante")),
                            .Nombres = Convert.ToString(lector("Nombres")),
                            .Apellidos = Convert.ToString(lector("Apellidos")),
                            .IdMateria = Convert.ToInt32(lector("IdMateria")),
                            .CodigoMateria = Convert.ToString(lector("CodigoMateria")),
                            .NombreMateria = Convert.ToString(lector("NombreMateria")),
                            .Periodo = Convert.ToString(lector("Periodo")),
                            .Nota = Convert.ToDecimal(lector("Nota"))
                        }
                            resultados.Add(registro)
                        End While
                    End Using
                End Using
            End Using

            Return resultados
        End Function

        ' Valida unicidad compuesta: IdEstudiante + IdMateria + Periodo (excluyendo el Id actual al editar)
        Public Function ExisteCalificacion(ByVal idEstudiante As Integer, ByVal idMateria As Integer, ByVal periodo As String, Optional ByVal idExcluir As Integer = 0) As Boolean
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Calificacion_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar, 20).Value = "CONSULTAR"
                    comando.Parameters.Add("@IdEstudiante", SqlDbType.Int).Value = idEstudiante
                    comando.Parameters.Add("@IdMateria", SqlDbType.Int).Value = idMateria
                    comando.Parameters.Add("@Periodo", SqlDbType.NVarChar, 10).Value = periodo.Trim()

                    conexion.Open()
                    Using lector As SqlDataReader = comando.ExecuteReader()
                        While lector.Read()
                            Dim idEncontrado As Integer = Convert.ToInt32(lector("Id"))
                            ' Si el registro encontrado tiene un Id distinto al que se está editando, es un duplicado
                            If idEncontrado <> idExcluir Then
                                Return True
                            End If
                        End While
                        Return False
                    End Using
                End Using
            End Using
        End Function

        Public Sub InsertarCalificacion(ByVal modelo As CalificacionModel)
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Calificacion_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar, 20).Value = "INSERTAR"
                    comando.Parameters.Add("@IdEstudiante", SqlDbType.Int).Value = modelo.IdEstudiante
                    comando.Parameters.Add("@IdMateria", SqlDbType.Int).Value = modelo.IdMateria
                    comando.Parameters.Add("@Periodo", SqlDbType.NVarChar, 10).Value = modelo.Periodo.Trim()

                    Dim paramNota As New SqlParameter("@Nota", SqlDbType.Decimal) With {
                    .Precision = 4,
                    .Scale = 2,
                    .Value = modelo.Nota
                }
                    comando.Parameters.Add(paramNota)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Sub ActualizarCalificacion(ByVal modelo As CalificacionModel)
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Calificacion_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar, 20).Value = "ACTUALIZAR"
                    comando.Parameters.Add("@Id", SqlDbType.Int).Value = modelo.Id
                    comando.Parameters.Add("@IdEstudiante", SqlDbType.Int).Value = modelo.IdEstudiante
                    comando.Parameters.Add("@IdMateria", SqlDbType.Int).Value = modelo.IdMateria
                    comando.Parameters.Add("@Periodo", SqlDbType.NVarChar, 10).Value = modelo.Periodo.Trim()

                    Dim paramNota As New SqlParameter("@Nota", SqlDbType.Decimal) With {
                    .Precision = 4,
                    .Scale = 2,
                    .Value = modelo.Nota
                }
                    comando.Parameters.Add(paramNota)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Sub EliminarCalificacion(ByVal id As Integer)
            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_Calificacion_CRUD", conexion)
                    comando.CommandType = CommandType.StoredProcedure
                    comando.Parameters.Add("@Operacion", SqlDbType.VarChar, 20).Value = "ELIMINAR"
                    comando.Parameters.Add("@Id", SqlDbType.Int).Value = id

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using
        End Sub

    End Class

End Namespace
