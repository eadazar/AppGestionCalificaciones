@ModelType IEnumerable(Of GestionCalificaciones.Models.GestionCalificaciones.Models.MateriaModel)

@Code
    ViewData("Title") = "Materia"
End Code

<div class="container mt-4">
    <h2>Materias registradas</h2>
    <hr />

    <!-- Contenedor para alertas dinámicas -->
    <div id="alertaMensaje" class="alert d-none" role="alert"></div>

    <!-- Formulario de registro / edición -->
    <div class="card mb-4">
        <div class="card-header bg-primary text-white" id="tituloFormulario">
            Nueva Materia
        </div>
        <div class="card-body">
            <form id="formNuevaMateria">
                <!-- Campo oculto para controlar el Id en modo edición -->
                <input type="hidden" id="Id" name="Id" value="0" />

                <div class="row">
                    <div class="col-md-2 mb-2">
                        <label for="Codigo">Código <span class="text-danger">*</span></label>
                        <input type="text" id="Codigo" name="Codigo" class="form-control" required />
                    </div>
                    <div class="col-md-3 mb-2">
                        <label for="Nombre">Nombre <span class="text-danger">*</span></label>
                        <input type="text" id="Nombre" name="Nombre" class="form-control" required />
                    </div>
                    <div class="col-md-3 mb-2">
                        <label for="Semestre">Semestre</label>
                        <input type="text" id="Semestre" name="Semestre" class="form-control" />
                    </div>
                </div>
                <div class="mt-2">
                    <button type="submit" class="btn btn-success" id="btnGuardar">Guardar Materia</button>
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
                    <th>Código Materia</th>
                    <th>Nombre</th>
                    <th>Semestre</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody id="tablaMateriasBody">
                <!-- El contenido se renderizará dinámicamente con JS -->
            </tbody>
        </table>
    </div>

    <!-- Controles de paginación -->
    <nav aria-label="Navegación de materias" class="d-flex justify-content-between align-items-center mt-3">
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
        window.MateriaConfig = {
            materiasIniciales: @Html.Raw(Newtonsoft.Json.JsonConvert.SerializeObject(
                Model.Select(Function(e) New With {
                    .Id = e.Id,
                    .Codigo = e.Codigo,
                    .Nombre = e.Nombre,
                    .Semestre = e.Semestre
                })
            )),
            urls: {
                insertar: '@Url.Action("Insertar", "Materia")',
                actualizar: '@Url.Action("Actualizar", "Materia")',
                eliminar: '@Url.Action("Eliminar", "Materia")',
                obtenerTodos: '@Url.Action("ObtenerMateriasJson", "Materia")'
            }
        };
    </script>
    <script src="~/Scripts/Materia/index.js"></script>
End Section