document.addEventListener("DOMContentLoaded", function () {
	// Leer configuración inyectada desde la vista Razor
	const config = window.MateriaConfig || {};
	let materiasLista = config.materiasIniciales || [];
	const urls = config.urls || {};

	const form = document.getElementById("formNuevaMateria");
	const alerta = document.getElementById("alertaMensaje");
	const tituloFormulario = document.getElementById("tituloFormulario");
	const btnCancelarEdicion = document.getElementById("btnCancelarEdicion");
	const inputId = document.getElementById("Id");

	const registrosPorPagina = 10;
	let paginaActual = 1;
	let materiaSeleccionada = null;

	renderizarTabla();

	// Botón para cancelar la edición y limpiar el formulario
	btnCancelarEdicion.addEventListener("click", function () {
		limpiarFormulario();
	});

	// Lógica de inserción y actualización
	form.addEventListener("submit", function (e) {
		e.preventDefault();

		const idMateria = parseInt(inputId.value) || 0;
		const esEdicion = idMateria > 0;
		const codigoIngresado = document.getElementById("Codigo").value.trim();

		// Validación de unicidad en memoria (excluyendo el propio Id si es edición)
		const codigoDuplicadoLocal = materiasLista.some(
			mat => mat.Id !== idMateria && mat.Codigo.trim().toLowerCase() === codigoIngresado.toLowerCase()
		);

		if (codigoDuplicadoLocal) {
			mostrarAlerta(`El código '${codigoIngresado}' ya pertenece a otra materia registrada. Verifique e intente de nuevo.`, "alert-warning");
			document.getElementById("Codigo").focus();
			return;
		}

		const datosMateria = {
			Id: idMateria,
			Codigo: codigoIngresado,
			Nombre: document.getElementById("Nombre").value.trim(),
			Semestre: document.getElementById("Semestre").value
		};

		const urlDestino = esEdicion ? urls.actualizar : urls.insertar;

		fetch(urlDestino, {
			method: 'POST',
			headers: { 'Content-Type': 'application/json; charset=utf-8' },
			body: JSON.stringify(datosMateria)
		})
			.then(response => response.json())
			.then(data => {
				if (data.exito) {
					mostrarAlerta(data.mensaje, "alert-success");
					limpiarFormulario();
					// Si es nuevo registro va a la última página; si es edición conserva la página actual
					actualizarTablaMaterias(!esEdicion);
				} else {
					mostrarAlerta(data.mensaje, "alert-danger");
					document.getElementById("Codigo").focus();
				}
			})
			.catch(error => {
				mostrarAlerta("Ocurrió un error de comunicación con el servidor.", "alert-danger");
				console.error("Error:", error);
			});
	});

	// Eventos de los botones de las ventanas emergentes
	document.getElementById("btnConfirmarSi").addEventListener("click", function () {
		cerrarModal("modalConfirmarEliminar");
		if (materiaSeleccionada) {
			ejecutarEliminacion(materiaSeleccionada.Id, false);
		}
	});

	document.getElementById("btnConfirmarNo").addEventListener("click", function () {
		cerrarModal("modalConfirmarEliminar");
		materiaSeleccionada = null;
	});

	document.getElementById("btnCascadaAceptar").addEventListener("click", function () {
		cerrarModal("modalConfirmarCascada");
		if (materiaSeleccionada) {
			ejecutarEliminacion(materiaSeleccionada.Id, true);
		}
	});

	document.getElementById("btnCascadaCancelar").addEventListener("click", function () {
		cerrarModal("modalConfirmarCascada");
		materiaSeleccionada = null;
	});

	function cargarMateriaEnFormulario(id) {
		const mat = materiasLista.find(e => e.Id === id);
		if (!mat) return;

		inputId.value = mat.Id;
		document.getElementById("Codigo").value = mat.Codigo;
		document.getElementById("Nombre").value = mat.Nombre;
		document.getElementById("Semestre").value = mat.Semestre;
		
		tituloFormulario.textContent = `Editando Materia: ${mat.Codigo}`;
		tituloFormulario.classList.remove("bg-primary");
		tituloFormulario.classList.add("bg-warning", "text-dark");
		btnCancelarEdicion.classList.remove("d-none");

		form.scrollIntoView({ behavior: "smooth", block: "center" });
		document.getElementById("Codigo").focus();
	}

	function limpiarFormulario() {
		form.reset();
		inputId.value = "0";
		tituloFormulario.textContent = "Nueva Materia";
		tituloFormulario.classList.remove("bg-warning", "text-dark");
		tituloFormulario.classList.add("bg-primary", "text-white");
		btnCancelarEdicion.classList.add("d-none");
	}

	function ejecutarEliminacion(id, confirmarCascada) {
		fetch(urls.eliminar, {
			method: 'POST',
			headers: { 'Content-Type': 'application/json; charset=utf-8' },
			body: JSON.stringify({ id: id, confirmarCascada: confirmarCascada })
		})
			.then(response => response.json())
			.then(data => {
				if (data.exito) {
					mostrarAlerta(data.mensaje, "alert-success");
					// Si se eliminó la materia que estaba cargado en edición, limpiar formulario
					if (parseInt(inputId.value) === id) {
						limpiarFormulario();
					}
					materiaSeleccionada = null;
					actualizarTablaMaterias(false);
				} else if (data.requiereConfirmacion) {
					document.getElementById("mensajeCascada").textContent = `La materia ${materiaSeleccionada.Codigo} tiene calificaciones asociadas. ¿Desea eliminar las calificaciones?`;
					abrirModal("modalConfirmarCascada");
				} else {
					mostrarAlerta(data.mensaje, "alert-danger");
				}
			})
			.catch(error => {
				mostrarAlerta("Ocurrió un error al intentar eliminar el registro.", "alert-danger");
				console.error("Error:", error);
			});
	}

	function actualizarTablaMaterias(irUltimaPagina) {
		fetch(urls.obtenerTodos)
			.then(response => response.json())
			.then(data => {
				if (data.exito) {
					materiasLista = data.datos;
					const totalPaginas = Math.ceil(materiasLista.length / registrosPorPagina) || 1;
					if (irUltimaPagina || paginaActual > totalPaginas) {
						paginaActual = totalPaginas;
					}
					renderizarTabla();
				}
			});
	}

	function renderizarTabla() {
		const tbody = document.getElementById("tablaMateriasBody");
		tbody.innerHTML = "";

		const inicio = (paginaActual - 1) * registrosPorPagina;
		const fin = inicio + registrosPorPagina;
		const materiasPagina = materiasLista.slice(inicio, fin);

		if (materiasPagina.length === 0) {
			tbody.innerHTML = `<tr><td colspan="6" class="text-center">No hay materias registradas.</td></tr>`;
		} else {
			materiasPagina.forEach(mat => {
				const fila = `
                            <tr>
                                <td>${mat.Codigo}</td>
                                <td>${mat.Nombre}</td>
                                <td>${mat.Semestre}</td>
                                <td class="text-center">
                                    <button type="button" class="btn btn-warning btn-sm btn-editar me-1 mr-1" data-id="${mat.Id}">
                                        Editar
                                    </button>
                                    <button type="button" class="btn btn-danger btn-sm btn-eliminar" data-id="${mat.Id}" data-codigo="${mat.Codigo}">
                                        Eliminar
                                    </button>
                                </td>
                            </tr>`;
				tbody.innerHTML += fila;
			});

			// Asignar evento clic a cada botón Editar generado
			tbody.querySelectorAll(".btn-editar").forEach(boton => {
				boton.addEventListener("click", function () {
					const id = parseInt(this.getAttribute("data-id"));
					cargarMateriaEnFormulario(id);
				});
			});

			// Asignar evento clic a cada botón Eliminar generado
			tbody.querySelectorAll(".btn-eliminar").forEach(boton => {
				boton.addEventListener("click", function () {
					materiaSeleccionada = {
						Id: parseInt(this.getAttribute("data-id")),
						Codigo: this.getAttribute("data-codigo")
					};
					abrirModal("modalConfirmarEliminar");
				});
			});
		}
		renderizarPaginacion();
	}

	function renderizarPaginacion() {
		const totalPaginas = Math.ceil(materiasLista.length / registrosPorPagina);
		const controles = document.getElementById("controlesPaginacion");
		const info = document.getElementById("infoPaginacion");

		controles.innerHTML = "";
		info.textContent = `Mostrando página ${totalPaginas === 0 ? 0 : paginaActual} de ${totalPaginas} (${materiasLista.length} registros)`;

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

	function mostrarAlerta(mensaje, clase) {
		alerta.textContent = mensaje;
		alerta.className = `alert ${clase}`;
		setTimeout(() => {
			alerta.className = "alert d-none";
		}, 4000);
	}

	function abrirModal(idModal) {
		const el = document.getElementById(idModal);
		if (window.bootstrap && bootstrap.Modal) {
			const modal = bootstrap.Modal.getOrCreateInstance(el);
			modal.show();
		} else if (window.jQuery) {
			$(el).modal('show');
		}
	}

	function cerrarModal(idModal) {
		const el = document.getElementById(idModal);
		if (window.bootstrap && bootstrap.Modal) {
			const modal = bootstrap.Modal.getInstance(el);
			if (modal) modal.hide();
		} else if (window.jQuery) {
			$(el).modal('hide');
		}
	}
});