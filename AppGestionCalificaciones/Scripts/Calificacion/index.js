document.addEventListener("DOMContentLoaded", function () {
    const config = window.CalificacionConfig || {};
    let calificacionesLista = config.calificacionesIniciales || [];
    const urls = config.urls || {};

    const form = document.getElementById("formNuevaCalificacion");
    const alerta = document.getElementById("alertaMensaje");
    const tituloFormulario = document.getElementById("tituloFormulario");
    const btnCancelarEdicion = document.getElementById("btnCancelarEdicion");
    const btnGuardar = document.getElementById("btnGuardar");
    const inputId = document.getElementById("Id");

    // Controles de búsqueda
    const inputBuscarEstudiante = document.getElementById("BuscarEstudiante");
    const listaEstudiantes = document.getElementById("resultadosEstudiantes");
    const hiddenIdEstudiante = document.getElementById("IdEstudiante");

    const inputBuscarMateria = document.getElementById("BuscarMateria");
    const listaMaterias = document.getElementById("resultadosMaterias");
    const hiddenIdMateria = document.getElementById("IdMateria");

    const inputPeriodo = document.getElementById("Periodo");
    const inputNota = document.getElementById("Nota");

    // Controles del Modal de Eliminación
    const modalEliminarEl = document.getElementById("modalConfirmarEliminar");
    const btnConfirmarEliminar = document.getElementById("btnConfirmarEliminar");
    const btnCancelarEliminar = document.getElementById("btnCancelarEliminar");
    let idCalificacionAEliminar = 0;

    const registrosPorPagina = 10;
    let paginaActual = 1;

    renderizarTabla();

    // --- 1. BUSCADORES DINÁMICOS ---
    async function buscarCoincidencias(url, termino, contenedorLista, inputTexto, inputHidden) {
        inputHidden.value = "0";
        const texto = termino.trim();

        if (texto.length === 0) {
            contenedorLista.innerHTML = "";
            contenedorLista.classList.add("d-none");
            return;
        }

        try {
            const resp = await fetch(`${url}?termino=${encodeURIComponent(texto)}`);
            const res = await resp.json();

            contenedorLista.innerHTML = "";

            if (res.exito && res.datos && res.datos.length > 0) {
                res.datos.forEach(item => {
                    const opcion = document.createElement("button");
                    opcion.type = "button";
                    opcion.className = "list-group-item list-group-item-action py-2";
                    opcion.textContent = item.Texto;

                    opcion.addEventListener("click", function () {
                        inputTexto.value = item.Texto;
                        inputHidden.value = item.Id;
                        contenedorLista.innerHTML = "";
                        contenedorLista.classList.add("d-none");
                    });

                    contenedorLista.appendChild(opcion);
                });
                contenedorLista.classList.remove("d-none");
            } else {
                contenedorLista.innerHTML = `<div class="list-group-item text-muted small">Sin coincidencias</div>`;
                contenedorLista.classList.remove("d-none");
            }
        } catch (err) {
            console.error("Error en búsqueda dinámica:", err);
        }
    }

    inputBuscarEstudiante.addEventListener("input", function () {
        buscarCoincidencias(
            urls.buscarEstudiantes,
            this.value,
            listaEstudiantes,
            inputBuscarEstudiante,
            hiddenIdEstudiante
        );
    });

    inputBuscarMateria.addEventListener("input", function () {
        buscarCoincidencias(
            urls.buscarMaterias,
            this.value,
            listaMaterias,
            inputBuscarMateria,
            hiddenIdMateria
        );
    });

    // Cerrar listas desplegables si se hace clic fuera
    document.addEventListener("click", function (e) {
        if (!inputBuscarEstudiante.contains(e.target) && !listaEstudiantes.contains(e.target)) {
            listaEstudiantes.classList.add("d-none");
        }
        if (!inputBuscarMateria.contains(e.target) && !listaMaterias.contains(e.target)) {
            listaMaterias.classList.add("d-none");
        }
    });

    // --- 2. VALIDACIONES Y GUARDADO (CREAR Y EDITAR) ---
    form.addEventListener("submit", async function (e) {
        e.preventDefault();
        ocultarAlerta();

        const idActual = parseInt(inputId.value, 10) || 0;
        const esEdicion = idActual > 0;

        const idEstudiante = parseInt(hiddenIdEstudiante.value, 10) || 0;
        const idMateria = parseInt(hiddenIdMateria.value, 10) || 0;
        const periodo = inputPeriodo.value.trim();
        const notaTexto = inputNota.value.trim();
        const nota = parseFloat(notaTexto);

        if (idEstudiante <= 0) {
            mostrarAlerta("Debes buscar y seleccionar un estudiante de la lista desplegable.", "warning");
            inputBuscarEstudiante.focus();
            return;
        }

        if (idMateria <= 0) {
            mostrarAlerta("Debes buscar y seleccionar una materia de la lista desplegable.", "warning");
            inputBuscarMateria.focus();
            return;
        }

        if (!periodo || periodo.length > 10) {
            mostrarAlerta("El periodo es obligatorio y máximo de 10 caracteres (Ej: 2026-1).", "warning");
            inputPeriodo.focus();
            return;
        }

        if (notaTexto === "" || isNaN(nota) || nota < 0 || nota > 10) {
            mostrarAlerta("La nota es obligatoria y debe ser un valor numérico entre 0.00 y 10.00.", "warning");
            inputNota.focus();
            return;
        }

        // Validación preventiva de unicidad compuesta excluyendo el registro actual si estamos editando
        const yaExiste = calificacionesLista.some(c =>
            c.Id !== idActual &&
            c.IdEstudiante === idEstudiante &&
            c.IdMateria === idMateria &&
            (c.Periodo || "").trim().toLowerCase() === periodo.toLowerCase()
        );

        if (yaExiste) {
            mostrarAlerta("Ya existe una calificación registrada para este estudiante, materia y periodo.", "warning");
            return;
        }

        const payload = {
            Id: idActual,
            IdEstudiante: idEstudiante,
            IdMateria: idMateria,
            Periodo: periodo,
            Nota: nota
        };

        const urlDestino = esEdicion ? urls.editar : urls.crear;

        btnGuardar.disabled = true;
        btnGuardar.textContent = esEdicion ? "Actualizando..." : "Guardando...";

        try {
            const respuesta = await fetch(urlDestino, {
                method: "POST",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                body: JSON.stringify(payload)
            });

            const resultado = await respuesta.json();

            if (resultado.exito) {
                mostrarAlerta(resultado.mensaje, "success");
                limpiarFormulario();
                await recargarCalificaciones();
            } else {
                mostrarAlerta(resultado.mensaje || "No se pudo guardar la calificación.", "danger");
            }
        } catch (error) {
            mostrarAlerta("Error de comunicación con el servidor.", "danger");
        } finally {
            btnGuardar.disabled = false;
            btnGuardar.textContent = "Guardar Calificacion";
        }
    });

    // --- 3. ELIMINACIÓN CON CONFIRMACIÓN ---
    function abrirModalEliminar() {
        if (window.bootstrap && bootstrap.Modal) {
            bootstrap.Modal.getOrCreateInstance(modalEliminarEl).show();
        } else if (window.$ && $(modalEliminarEl).modal) {
            $(modalEliminarEl).modal("show");
        }
    }

    function cerrarModalEliminar() {
        if (window.bootstrap && bootstrap.Modal) {
            const instancia = bootstrap.Modal.getInstance(modalEliminarEl);
            if (instancia) instancia.hide();
        } else if (window.$ && $(modalEliminarEl).modal) {
            $(modalEliminarEl).modal("hide");
        }
    }

    btnCancelarEliminar.addEventListener("click", function () {
        idCalificacionAEliminar = 0;
        cerrarModalEliminar();
    });

    btnConfirmarEliminar.addEventListener("click", async function () {
        if (idCalificacionAEliminar <= 0) return;

        btnConfirmarEliminar.disabled = true;
        btnConfirmarEliminar.textContent = "Eliminando...";

        try {
            const respuesta = await fetch(urls.eliminar, {
                method: "POST",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                body: JSON.stringify({ id: idCalificacionAEliminar })
            });

            const resultado = await respuesta.json();
            cerrarModalEliminar();

            if (resultado.exito) {
                // Si el registro eliminado estaba cargado en el formulario de edición, lo limpiamos
                if (parseInt(inputId.value, 10) === idCalificacionAEliminar) {
                    limpiarFormulario();
                }
                mostrarAlerta(resultado.mensaje, "success");
                await recargarCalificaciones();
            } else {
                mostrarAlerta(resultado.mensaje || "No se pudo eliminar la calificación.", "danger");
            }
        } catch (error) {
            cerrarModalEliminar();
            mostrarAlerta("Error de comunicación con el servidor al intentar eliminar.", "danger");
        } finally {
            idCalificacionAEliminar = 0;
            btnConfirmarEliminar.disabled = false;
            btnConfirmarEliminar.textContent = "SI";
        }
    });

    // --- 4. REFRESCAR TABLA Y UTILIDADES ---
    async function recargarCalificaciones() {
        try {
            const resp = await fetch(urls.obtenerTodos);
            const res = await resp.json();
            if (res.exito) {
                calificacionesLista = res.datos || [];
                paginaActual = 1;
                renderizarTabla();
            }
        } catch (err) {
            console.error("Error al recargar calificaciones:", err);
        }
    }

    function mostrarAlerta(mensaje, tipo) {
        alerta.textContent = mensaje;
        alerta.className = `alert alert-${tipo}`;
        alerta.classList.remove("d-none");
    }

    function ocultarAlerta() {
        alerta.classList.add("d-none");
    }

    btnCancelarEdicion.addEventListener("click", function () {
        limpiarFormulario();
        ocultarAlerta();
    });

    function limpiarFormulario() {
        form.reset();
        inputId.value = "0";
        hiddenIdEstudiante.value = "0";
        hiddenIdMateria.value = "0";
        listaEstudiantes.innerHTML = "";
        listaEstudiantes.classList.add("d-none");
        listaMaterias.innerHTML = "";
        listaMaterias.classList.add("d-none");
        tituloFormulario.textContent = "Nueva Calificacion";
        tituloFormulario.classList.remove("bg-warning", "text-dark");
        tituloFormulario.classList.add("bg-primary", "text-white");
        btnCancelarEdicion.classList.add("d-none");
    }

    // --- 5. RENDERIZADO DE TABLA Y PAGINACIÓN ---
    function renderizarTabla() {
        const tbody = document.getElementById("tablaCalificacionesBody");
        tbody.innerHTML = "";

        const inicio = (paginaActual - 1) * registrosPorPagina;
        const fin = inicio + registrosPorPagina;
        const calificacionesPagina = calificacionesLista.slice(inicio, fin);

        if (calificacionesPagina.length === 0) {
            tbody.innerHTML = `<tr><td colspan="8" class="text-center">No hay calificaciones registradas.</td></tr>`;
        } else {
            calificacionesPagina.forEach(cal => {
                const fila = `
					<tr>
						<td>${cal.CodigoEstudiante}</td>
						<td>${cal.Nombres}</td>
						<td>${cal.Apellidos}</td>
						<td>${cal.CodigoMateria}</td>
						<td>${cal.NombreMateria}</td>
						<td>${cal.Periodo}</td>
						<td>${Number(cal.Nota).toFixed(2)}</td>
						<td class="text-center">
							<button type="button" class="btn btn-warning btn-sm btn-editar me-1 mr-1" data-id="${cal.Id}">
								Editar
							</button>
							<button type="button" class="btn btn-danger btn-sm btn-eliminar" data-id="${cal.Id}" data-codigo="${cal.CodigoEstudiante}">
								Eliminar
							</button>
						</td>
					</tr>`;
                tbody.innerHTML += fila;
            });

            // Eventos para botones Editar
            tbody.querySelectorAll(".btn-editar").forEach(boton => {
                boton.addEventListener("click", function () {
                    const idSeleccionado = parseInt(this.getAttribute("data-id"), 10);
                    const registro = calificacionesLista.find(c => c.Id === idSeleccionado);

                    if (!registro) return;

                    ocultarAlerta();

                    // Cargar valores en el formulario
                    inputId.value = registro.Id;
                    hiddenIdEstudiante.value = registro.IdEstudiante;
                    inputBuscarEstudiante.value = `${registro.CodigoEstudiante} - ${registro.Nombres} ${registro.Apellidos}`;

                    hiddenIdMateria.value = registro.IdMateria;
                    inputBuscarMateria.value = `${registro.CodigoMateria} - ${registro.NombreMateria}`;

                    inputPeriodo.value = registro.Periodo;
                    inputNota.value = Number(registro.Nota).toFixed(2);

                    // Cambiar apariencia del formulario a modo edición
                    tituloFormulario.textContent = "Editar Calificacion";
                    tituloFormulario.classList.remove("bg-primary", "text-white");
                    tituloFormulario.classList.add("bg-warning", "text-dark");
                    btnCancelarEdicion.classList.remove("d-none");

                    // Desplazar suavemente hacia el formulario
                    form.scrollIntoView({ behavior: "smooth", block: "center" });
                });
            });

            // Eventos para botones Eliminar
            tbody.querySelectorAll(".btn-eliminar").forEach(boton => {
                boton.addEventListener("click", function () {
                    ocultarAlerta();
                    idCalificacionAEliminar = parseInt(this.getAttribute("data-id"), 10) || 0;
                    if (idCalificacionAEliminar > 0) {
                        abrirModalEliminar();
                    }
                });
            });
        }
        renderizarPaginacion();
    }

    function renderizarPaginacion() {
        const totalPaginas = Math.ceil(calificacionesLista.length / registrosPorPagina);
        const controles = document.getElementById("controlesPaginacion");
        const info = document.getElementById("infoPaginacion");

        controles.innerHTML = "";
        info.textContent = `Mostrando página ${totalPaginas === 0 ? 0 : paginaActual} de ${totalPaginas} (${calificacionesLista.length} registros)`;

        if (totalPaginas <= 1) return;

        // Botón Anterior
        controles.innerHTML += `
			<li class="page-item ${paginaActual === 1 ? 'disabled' : ''}">
				<a class="page-link" href="#" data-pagina="${paginaActual - 1}">Anterior</a>
			</li>`;

        // Números de página
        for (let i = 1; i <= totalPaginas; i++) {
            controles.innerHTML += `
				<li class="page-item ${i === paginaActual ? 'active' : ''}">
					<a class="page-link" href="#" data-pagina="${i}">${i}</a>
				</li>`;
        }

        // Botón Siguiente
        controles.innerHTML += `
			<li class="page-item ${paginaActual === totalPaginas ? 'disabled' : ''}">
				<a class="page-link" href="#" data-pagina="${paginaActual + 1}">Siguiente</a>
			</li>`;

        controles.querySelectorAll("a.page-link").forEach(enlace => {
            enlace.addEventListener("click", function (e) {
                e.preventDefault();
                const nuevaPagina = parseInt(this.getAttribute("data-pagina"));
                if (nuevaPagina >= 1 && nuevaPagina <= totalPaginas) {
                    paginaActual = nuevaPagina;
                    renderizarTabla();
                }
            });
        });
    }
});