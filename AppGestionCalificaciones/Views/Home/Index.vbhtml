@Code
    ViewData("Title") = "Home Page"
End Code

<main>
    <section class="row" aria-labelledby="aspnetTitle">
        <h1 id="title">Panel de administración</h1>
        <p class="lead">En las siguientes opciones podrás gestionar la información de estudiantes, materias, calificaciones de estudiantes por materia y consultar los estudiantes que tienen al menos una calificación mayor o igual a 5.0</p>
    </section>

    <div class="row">
        <div class="col-md-3">
            <a href="@Url.Action("Index", "Estudiante")" class="btn btn-primary btn-block">
                Gestionar estudiantes
            </a>
        </div>
        <div class="col-md-3">
            <a href="@Url.Action("Index", "Materia")" class="btn btn-secondary btn-block">
                Gestionar materias
            </a>
        </div>
        <div class="col-md-3">
            <a href="@Url.Action("Index", "Calificacion")" class="btn btn-success btn-block">
                Gestionar calificaciones
            </a>
        </div>
        <div class="col-md-3">
            <a href="@Url.Action("Index", "Consulta")" class="btn btn-danger btn-block">
                Consultar estudiantes con nota mayor a 5.0
            </a>
        </div>
    </div>
</main>
