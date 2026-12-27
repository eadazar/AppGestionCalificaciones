document.addEventListener("DOMContentLoaded", function () {
	// Leer configuración inyectada desde la vista Razor
	const config = window.EstudianteConfig || {};
	let estudiantesLista = config.estudiantesIniciales || [];
	const urls = config.urls || {};

	const form = document.getElementById("formNuevoEstudiante");
	const alerta = document.getElementById("alertaMensaje");
	const tituloFormulario = document.getElementById("tituloFormulario");
	const btnCancelarEdicion = document.getElementById("btnCancelarEdicion");
	const inputId = document.getElementById("Id");
		
	const registrosPorPagina = 10;
	let paginaActual = 1;
	let estudianteSeleccionado = null;

	renderizarTabla();

	// Botón para cancelar la edición y limpiar el formulario
	btnCancelarEdicion.addEventListener("click", function () {
		limpiarFormulario();
	});

	// Lógica de inserción y actualización
	form.addEventListener("submit", function (e) {
		e.preventDefault();

		const idEstudiante = parseInt(inputId.value) || 0;
		const esEdicion = idEstudiante > 0;
		const codigoIngresado = document.getElementById("Codigo").value.trim();

		// Validación de unicidad en memoria (excluyendo el propio Id si es edición)
		const codigoDuplicadoLocal = estudiantesLista.some(
			est => est.Id !== idEstudiante && est.Codigo.trim().toLowerCase() === codigoIngresado.toLowerCase()
		);

		if (codigoDuplicadoLocal) {
			mostrarAlerta(`El código '${codigoIngresado}' ya pertenece a otro estudiante registrado. Verifique e intente de nuevo.`, "alert-warning");
			document.getElementById("Codigo").focus();
			return;
		}

		const datosEstudiante = {
			Id: idEstudiante,
			Codigo: codigoIngresado,
			Nombres: document.getElementById("Nombres").value.trim(),
			Apellidos: document.getElementById("Apellidos").value.trim(),
			FechaNacimiento: document.getElementById("FechaNacimiento").value,
			Sexo: document.getElementById("Sexo").value
		};

		const urlDestino = esEdicion ? urls.actualizar : urls.insertar;

		fetch(urlDestino, {
			method: 'POST',
			headers: { 'Content-Type': 'application/json; charset=utf-8' },
			body: JSON.stringify(datosEstudiante)
		})
			.then(response => response.json())
			.then(data => {
				if (data.exito) {
					mostrarAlerta(data.mensaje, "alert-success");
					limpiarFormulario();
					// Si es nuevo registro va a la última página; si es edición conserva la página actual
					actualizarTablaEstudiantes(!esEdicion);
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
		if (estudianteSeleccionado) {
			ejecutarEliminacion(estudianteSeleccionado.Id, false);
		}
	});

	document.getElementById("btnConfirmarNo").addEventListener("click", function () {
		cerrarModal("modalConfirmarEliminar");
		estudianteSeleccionado = null;
	});

	document.getElementById("btnCascadaAceptar").addEventListener("click", function () {
		cerrarModal("modalConfirmarCascada");
		if (estudianteSeleccionado) {
			ejecutarEliminacion(estudianteSeleccionado.Id, true);
		}
	});

	document.getElementById("btnCascadaCancelar").addEventListener("click", function () {
		cerrarModal("modalConfirmarCascada");
		estudianteSeleccionado = null;
	});

	function cargarEstudianteEnFormulario(id) {
		const est = estudiantesLista.find(e => e.Id === id);
		if (!est) return;

		inputId.value = est.Id;
		document.getElementById("Codigo").value = est.Codigo;
		document.getElementById("Nombres").value = est.Nombres;
		document.getElementById("Apellidos").value = est.Apellidos;
		document.getElementById("FechaNacimiento").value = est.FechaNacimiento;
		document.getElementById("Sexo").value = est.Sexo;

		tituloFormulario.textContent = `Editando Estudiante: ${est.Codigo}`;
		tituloFormulario.classList.remove("bg-primary");
		tituloFormulario.classList.add("bg-warning", "text-dark");
		btnCancelarEdicion.classList.remove("d-none");

		form.scrollIntoView({ behavior: "smooth", block: "center" });
		document.getElementById("Codigo").focus();
	}

	function limpiarFormulario() {
		form.reset();
		inputId.value = "0";
		tituloFormulario.textContent = "Nuevo Estudiante";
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
					// Si se eliminó el estudiante que estaba cargado en edición, limpiar formulario
					if (parseInt(inputId.value) === id) {
						limpiarFormulario();
					}
					estudianteSeleccionado = null;
					actualizarTablaEstudiantes(false);
				} else if (data.requiereConfirmacion) {
					document.getElementById("mensajeCascada").textContent = `El estudiante ${estudianteSeleccionado.Codigo} tiene calificaciones asociadas. ¿Desea eliminar las calificaciones?`;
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

	function actualizarTablaEstudiantes(irUltimaPagina) {
		fetch(urls.obtenerTodos)
			.then(response => response.json())
			.then(data => {
				if (data.exito) {
					estudiantesLista = data.datos;
					const totalPaginas = Math.ceil(estudiantesLista.length / registrosPorPagina) || 1;
					if (irUltimaPagina || paginaActual > totalPaginas) {
						paginaActual = totalPaginas;
					}
					renderizarTabla();
				}
			});
	}

	function renderizarTabla() {
		const tbody = document.getElementById("tablaEstudiantesBody");
		tbody.innerHTML = "";

		const inicio = (paginaActual - 1) * registrosPorPagina;
		const fin = inicio + registrosPorPagina;
		const estudiantesPagina = estudiantesLista.slice(inicio, fin);

		if (estudiantesPagina.length === 0) {
			tbody.innerHTML = `<tr><td colspan="6" class="text-center">No hay estudiantes registrados.</td></tr>`;
		} else {
			estudiantesPagina.forEach(est => {
				const fila = `
                            <tr>
                                <td>${est.Codigo}</td>
                                <td>${est.Nombres}</td>
                                <td>${est.Apellidos}</td>
                                <td>${est.FechaNacimiento}</td>
                                <td>${est.Sexo}</td>
                                <td class="text-center">
                                    <button type="button" class="btn btn-warning btn-sm btn-editar me-1 mr-1" data-id="${est.Id}">
                                        Editar
                                    </button>
                                    <button type="button" class="btn btn-danger btn-sm btn-eliminar" data-id="${est.Id}" data-codigo="${est.Codigo}">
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
					cargarEstudianteEnFormulario(id);
				});
			});

			// Asignar evento clic a cada botón Eliminar generado
			tbody.querySelectorAll(".btn-eliminar").forEach(boton => {
				boton.addEventListener("click", function () {
					estudianteSeleccionado = {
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
		const totalPaginas = Math.ceil(estudiantesLista.length / registrosPorPagina);
		const controles = document.getElementById("controlesPaginacion");
		const info = document.getElementById("infoPaginacion");

		controles.innerHTML = "";
		info.textContent = `Mostrando página ${totalPaginas === 0 ? 0 : paginaActual} de ${totalPaginas} (${estudiantesLista.length} registros)`;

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