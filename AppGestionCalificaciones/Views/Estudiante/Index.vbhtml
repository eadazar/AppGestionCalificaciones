@ModelType IEnumerable(Of GestionCalificaciones.Models.GestionCalificaciones.Models.EstudianteModel)

@Code
    ViewData("Title") = "Estudiante"
End Code

<div class="container mt-4">
    <h2>Estudiantes registrados</h2>
    <hr />

    <!-- Contenedor para alertas dinámicas -->
    <div id="alertaMensaje" class="alert d-none" role="alert"></div>

    <!-- Formulario de registro / edición -->
    <div class="card mb-4">
        <div class="card-header bg-primary text-white" id="tituloFormulario">
            Nuevo Estudiante
        </div>
        <div class="card-body">
            <form id="formNuevoEstudiante">
                <!-- Campo oculto para controlar el Id en modo edición -->
                <input type="hidden" id="Id" name="Id" value="0" />

                <div class="row">
                    <div class="col-md-2 mb-2">
                        <label for="Codigo">Código <span class="text-danger">*</span></label>
                        <input type="text" id="Codigo" name="Codigo" class="form-control" required />
                    </div>
                    <div class="col-md-3 mb-2">
                        <label for="Nombres">Nombres <span class="text-danger">*</span></label>
                        <input type="text" id="Nombres" name="Nombres" class="form-control" required />
                    </div>
                    <div class="col-md-3 mb-2">
                        <label for="Apellidos">Apellidos <span class="text-danger">*</span></label>
                        <input type="text" id="Apellidos" name="Apellidos" class="form-control" required />
                    </div>
                    <div class="col-md-2 mb-2">
                        <label for="FechaNacimiento">Fecha Nacimiento <span class="text-danger">*</span></label>
                        <input type="date" id="FechaNacimiento" name="FechaNacimiento" class="form-control" required />
                    </div>
                    <div class="col-md-2 mb-2">
                        <label for="Sexo">Sexo <span class="text-danger">*</span></label>
                        <select id="Sexo" name="Sexo" class="form-control" required>
                            <option value="">Seleccione...</option>
                            <option value="M">Masculino</option>
                            <option value="F">Femenino</option>
                            <option value="O">Otro</option>
                        </select>
                    </div>
                </div>
                <div class="mt-2">
                    <button type="submit" class="btn btn-success" id="btnGuardar">Guardar Estudiante</button>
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
                    <th>Fecha nacimiento</th>
                    <th>Sexo</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody id="tablaEstudiantesBody">
                <!-- El contenido se renderizará dinámicamente con JS -->
            </tbody>
        </table>
    </div>

    <!-- Controles de paginación -->
    <nav aria-label="Navegación de estudiantes" class="d-flex justify-content-between align-items-center mt-3">
        <span id="infoPaginacion" class="text-muted"></span>
        <ul class="pagination mb-0" id="controlesPaginacion"></ul>
    </nav>
</div>

<!-- Modal 1: Confirmación inicial -->
<div class="modal fade" id="modalConfirmarEliminar" tabindex="-1" role="dialog" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered" role="document">
        <div class="modal-content">
            <div class="modal-header bg-warning text-dark">
                <h5 class="modal-title">Confirmación</h5>
            </div>
            <div class="modal-body">
                ¿Esta seguro de eliminar el registro?
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-danger" id="btnConfirmarSi">SI</button>
                <button type="button" class="btn btn-secondary" id="btnConfirmarNo" data-dismiss="modal">NO</button>
            </div>
        </div>
    </div>
</div>

<!-- Modal 2: Confirmación de calificaciones asociadas -->
<div class="modal fade" id="modalConfirmarCascada" tabindex="-1" role="dialog" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered" role="document">
        <div class="modal-content">
            <div class="modal-header bg-danger text-white">
                <h5 class="modal-title">Calificaciones Asociadas</h5>
            </div>
            <div class="modal-body" id="mensajeCascada">
                <!-- Se llena dinámicamente con el código del estudiante -->
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-danger" id="btnCascadaAceptar">ACEPTAR</button>
                <button type="button" class="btn btn-secondary" id="btnCascadaCancelar" data-dismiss="modal">CANCELAR</button>
            </div>
        </div>
    </div>
</div>

@Section Scripts
    <script>
        window.EstudianteConfig = {
            estudiantesIniciales: @Html.Raw(Newtonsoft.Json.JsonConvert.SerializeObject(
                Model.Select(Function(e) New With {
                    .Id = e.Id,
                    .Codigo = e.Codigo,
                    .Nombres = e.Nombres,
                    .Apellidos = e.Apellidos,
                    .FechaNacimiento = e.FechaNacimiento.ToString("yyyy-MM-dd"),
                    .Sexo = e.Sexo
                })
            )),
            urls: {
                insertar: '@Url.Action("Insertar", "Estudiante")',
                actualizar: '@Url.Action("Actualizar", "Estudiante")',
                eliminar: '@Url.Action("Eliminar", "Estudiante")',
                obtenerTodos: '@Url.Action("ObtenerEstudiantesJson", "Estudiante")'
            }
        };
    </script>
    <script src="~/Scripts/Estudiante/index.js"></script>
End Section