@ModelType IEnumerable(Of GestionCalificaciones.Models.GestionCalificaciones.Models.ConsultaModel)

@Code
    ViewData("Title") = "Consulta de Calificaciones"
End Code

<div class="container mt-4">

    <h2>Estudiantes con calificaciones mayores o iguales a 5.0</h2>

    <hr />

    <div class="table-responsive">

        <table class="table table-striped table-bordered">

            <thead class="thead-dark">
                <tr>
                    <th>Código Estudiante</th>
                    <th>Nombres</th>
                    <th>Apellidos</th>
                    <th>Materia</th>
                    <th>Período</th>
                    <th>Nota</th>
                </tr>
            </thead>

            <tbody>

                @For Each item In Model

                    @<tr>
                        <td>@item.CodigoEstudiante</td>
                        <td>@item.Nombres</td>
                        <td>@item.Apellidos</td>
                        <td>@item.NombreMateria</td>
                        <td>@item.Periodo</td>
                        <td>@item.Nota.ToString("0.00")</td>
                    </tr>

                Next

            </tbody>

        </table>

    </div>

</div>