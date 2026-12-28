@Code
    ViewData("Title") = "App"
End Code

<main>
    <section class="row" aria-labelledby="aspnetTitle" style="margin-bottom: 25px;">
        <div class="col-md-12">
            <h1 id="title">Panel de administración</h1>
            <p class="lead">En las siguientes opciones podrás gestionar la información de estudiantes, materias, calificaciones de estudiantes por materia y consultar los estudiantes que tienen al menos una calificación mayor o igual a 5.0</p>
        </div>
    </section>

    <div class="row">
        <!-- Tarjeta 1: Estudiantes (Azul) -->
        <div class="col-md-3 col-sm-6">
            <div class="admin-card card-azul">
                <div>
                    <div class="admin-card-icon">&#127891;</div>
                    <h3>Estudiantes</h3>
                    <p>Registra, edita y administra el listado general de alumnos.</p>
                </div>
                <a href="@Url.Action("Index", "Estudiante")" class="admin-card-btn btn btn-primary btn-block">Gestionar</a>
            </div>
        </div>

        <!-- Tarjeta 2: Materias (Gris) -->
        <div class="col-md-3 col-sm-6">
            <div class="admin-card card-gris">
                <div>
                    <div class="admin-card-icon">&#128218;</div>
                    <h3>Materias</h3>
                    <p>Organiza las asignaturas disponibles y sus contenidos.</p>
                </div>
                <a href="@Url.Action("Index", "Materia")" class="admin-card-btn btn btn-success btn-block">Gestionar</a>
            </div>
        </div>

        <!-- Tarjeta 3: Calificaciones (Verde) -->
        <div class="col-md-3 col-sm-6">
            <div class="admin-card card-verde">
                <div>
                    <div class="admin-card-icon">&#128221;</div>
                    <h3>Calificaciones</h3>
                    <p>Asigna y actualiza las notas obtenidas por cada estudiante en sus materias.</p>
                </div>
                <a href="@Url.Action("Index", "Calificacion")" class="admin-card-btn btn btn-secondary btn-block">Gestionar</a>
            </div>
        </div>

        <!-- Tarjeta 4: Consulta (Rojo) -->
        <div class="col-md-3 col-sm-6">
            <div class="admin-card card-rojo">
                <div>
                    <div class="admin-card-icon">&#127942;</div>
                    <h3>Notas &ge; 5.0</h3>
                    <p>Consulta los estudiantes con al menos una calificación mayor o igual a 5.0.</p>
                </div>
                <a href="@Url.Action("Index", "Consulta")" class="admin-card-btn btn btn-danger btn-block">Consultar</a>
            </div>
        </div>
    </div>
</main>