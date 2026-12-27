@ModelType IEnumerable(Of GestionCalificaciones.Models.GestionCalificaciones.Models.CalificacionModel)

@Code
    ViewData("Title") = "Calificacion"
End Code

<div class="container mt-4">
    <h2>Calificaciones registradas</h2>
    <hr />

    <!-- Contenedor para alertas dinámicas -->
    <div id="alertaMensaje" class="alert d-none" role="alert"></div>

    <!-- Formulario de registro / edición -->
    <div class="card mb-4">
        <div class="card-header bg-primary text-white" id="tituloFormulario">
            Nueva Calificacion
        </div>
        <div class="card-body">
            <form id="formNuevaCalificacion" novalidate>
                <!-- Campo oculto para controlar el Id en modo edición -->
                <input type="hidden" id="Id" name="Id" value="0" />

                <div class="row">
                    <!-- Buscador de Estudiante -->
                    <div class="col-md-4 mb-2 position-relative">
                        <label for="BuscarEstudiante">Estudiante <span class="text-danger">*</span></label>
                        <input type="text" id="BuscarEstudiante" class="form-control"
                               placeholder="Buscar por código o nombre..." autocomplete="off" required />
                        <input type="hidden" id="IdEstudiante" name="IdEstudiante" value="0" />
                        <div id="resultadosEstudiantes" class="list-group position-absolute w-100 shadow d-none" style="z-index: 1050; max-height: 220px; overflow-y: auto;"></div>
                    </div>

                    <!-- Buscador de Materia -->
                    <div class="col-md-4 mb-2 position-relative">
                        <label for="BuscarMateria">Materia <span class="text-danger">*</span></label>
                        <input type="text" id="BuscarMateria" class="form-control"
                               placeholder="Buscar por código o materia..." autocomplete="off" required />
                        <input type="hidden" id="IdMateria" name="IdMateria" value="0" />
                        <div id="resultadosMaterias" class="list-group position-absolute w-100 shadow d-none" style="z-index: 1050; max-height: 220px; overflow-y: auto;"></div>
                    </div>

                    <div class="col-md-2 mb-2">
                        <label for="Periodo">Periodo <span class="text-danger">*</span></label>
                        <input type="text" id="Periodo" name="Periodo" class="form-control"
                               maxlength="10" placeholder="Ej: 2026-1" required />
                    </div>

                    <div class="col-md-2 mb-2">
                        <label for="Nota">Nota <span class="text-danger">*</span></label>
                        <input type="number" id="Nota" name="Nota" class="form-control"
                               step="0.01" min="0" max="10" placeholder="0.00" required />
                    </div>
                </div>
                <div class="mt-2">
                    <button type="submit" class="btn btn-success" id="btnGuardar">Guardar Calificacion</button>
                    <button type="button" class="btn btn-secondary d-none" id="btnCancelarEdicion">Cancelar Edición</button>
                </div>
            </form>
        </div>
    </div>

    <!-- Tabla de resultados -->
    <div class="table-responsive">
        <table class="table table-striped table-bordered">
            <thead class="thead-dark">
                <tr>
                    <th>Código Estudiante</th>
                    <th>Nombres</th>
                    <th>Apellidos</th>
                    <th>Código Materia</th>
                    <th>Nombre Materia</th>
                    <th>Periodo</th>
                    <th>Nota</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody id="tablaCalificacionesBody">
                <!-- El contenido se renderizará dinámicamente con JS -->
            </tbody>
        </table>
    </div>

    <!-- Controles de paginación -->
    <nav aria-label="Navegación de calificaciones" class="d-flex justify-content-between align-items-center mt-3">
        <span id="infoPaginacion" class="text-muted"></span>
        <ul class="pagination mb-0" id="controlesPaginacion"></ul>
    </nav>

    <!-- Modal de confirmación para eliminar -->
    <div class="modal fade" id="modalConfirmarEliminar" tabindex="-1" role="dialog" aria-labelledby="modalEliminarLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header bg-danger text-white">
                    <h5 class="modal-title" id="modalEliminarLabel">Confirmar Eliminación</h5>
                </div>
                <div class="modal-body">
                    <p class="mb-0">¿Esta seguro de eliminar el registro?</p>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger" id="btnConfirmarEliminar">SI</button>
                    <button type="button" class="btn btn-secondary" id="btnCancelarEliminar" data-dismiss="modal" data-bs-dismiss="modal">NO</button>
                </div>
            </div>
        </div>
    </div>
</div>

@Section Scripts
    <script>
        window.CalificacionConfig = {
            calificacionesIniciales: @Html.Raw(Newtonsoft.Json.JsonConvert.SerializeObject(
             Model.Select(Function(e) New With {
                 .Id = e.Id,
                 .IdEstudiante = e.IdEstudiante,
                 .CodigoEstudiante = e.CodigoEstudiante,
                 .Nombres = e.Nombres,
                 .Apellidos = e.Apellidos,
                 .IdMateria = e.IdMateria,
                 .CodigoMateria = e.CodigoMateria,
                 .NombreMateria = e.NombreMateria,
                 .Periodo = e.Periodo,
                 .Nota = e.Nota
             })
          )),
            urls: {
                obtenerTodos: '@Url.Action("ObtenerCalificacionesJson", "Calificacion")',
                crear: '@Url.Action("CrearCalificacion", "Calificacion")',
                editar: '@Url.Action("EditarCalificacion", "Calificacion")',
                eliminar: '@Url.Action("EliminarCalificacion", "Calificacion")',
                buscarEstudiantes: '@Url.Action("BuscarEstudiantesJson", "Calificacion")',
                buscarMaterias: '@Url.Action("BuscarMateriasJson", "Calificacion")'
            }
        };
    </script>
    <script src="~/Scripts/Calificacion/index.js"></script>
End Section