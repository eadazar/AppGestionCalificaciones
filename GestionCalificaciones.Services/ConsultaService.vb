Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports GestionCalificaciones.Models.GestionCalificaciones.Models

Namespace GestionCalificaciones.Services
    Public Class ConsultaService

        Private ReadOnly _cadenaConexion As String = ConfigurationManager.ConnectionStrings("GestionCalificaciones").ConnectionString

        Public Function ConsultarCalificacionesMinimas(notaMinima As Decimal) As List(Of ConsultaModel)

            Dim resultados As New List(Of ConsultaModel)

            Using conexion As New SqlConnection(_cadenaConexion)
                Using comando As New SqlCommand("dbo.SP_ConsultarEstudiantesCalificacionMinima", conexion)
                    comando.CommandType = CommandType.StoredProcedure

                    Dim parametro As SqlParameter = comando.Parameters.Add("@NotaMinima", SqlDbType.Decimal)

                    parametro.Precision = 4
                    parametro.Scale = 2
                    parametro.Value = notaMinima

                    conexion.Open()

                    Using lector As SqlDataReader = comando.ExecuteReader()
                        While lector.Read()
                            Dim registro As New ConsultaModel With {
                                .IdEstudiante = Convert.ToInt32(lector("IdEstudiante")),
                                .CodigoEstudiante = Convert.ToString(lector("CodigoEstudiante")),
                                .Nombres = Convert.ToString(lector("Nombres")),
                                .Apellidos = Convert.ToString(lector("Apellidos")),
                                .FechaNacimiento = Convert.ToDateTime(lector("FechaNacimiento")),
                                .Sexo = Convert.ToString(lector("Sexo")),
                                .IdMateria = Convert.ToInt32(lector("IdMateria")),
                                .CodigoMateria = Convert.ToString(lector("CodigoMateria")),
                                .NombreMateria = Convert.ToString(lector("NombreMateria")),
                                .SemestreMateria = If(lector("SemestreMateria") Is DBNull.Value, Nothing, Convert.ToString(lector("SemestreMateria"))),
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

    End Class
End Namespace
