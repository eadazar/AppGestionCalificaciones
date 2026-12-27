# Sistema de Gestión de Estudiantes y Calificaciones

Aplicación web desarrollada en **Visual Basic .NET (ASP.NET MVC)** sobre **.NET Framework 4.8** y **Microsoft SQL Server 2022**, orientada a la administración integral de estudiantes, materias y calificaciones. El proyecto implementa una arquitectura multicapa con comunicación asíncrona entre el cliente y el servidor mediante AJAX/JSON.

---

## Requisitos del sistema

Para compilar, desplegar y ejecutar la solución en un entorno local, se requiere:

* **Sistema Operativo:** Windows 10 / Windows 11.
* **IDE de Desarrollo:** Visual Studio 2019 (o superior) con la carga de trabajo *Desarrollo de ASP.NET y web* instalada.
* **Framework:** .NET Framework 4.8 Developer Pack.
* **Motor de Base de Datos:** Microsoft SQL Server 2022 y SQL Server Management Studio (SSMS).
* **Servidor Web Local:** IIS Express (integrado en Visual Studio) o Internet Information Services (IIS).
* **Navegador Web:** Cualquier navegador moderno (Google Chrome, Microsoft Edge, Mozilla Firefox).

---

## Dependencias de los proyectos

La solución (`AppGestionCalificaciones.sln`) está dividida en cuatro proyectos para garantizar la separación de responsabilidades:

### 1. Arquitectura y referencias internas
* **`AppGestionCalificaciones` (Capa de Presentación):** Proyecto web ASP.NET MVC. Referencia a `GestionCalificaciones.Models`, `GestionCalificaciones.Services` y `GestionCalificaciones.Utilities`.
* **`GestionCalificaciones.Services` (Capa de Negocio y Acceso a Datos):** Contiene la lógica de negocio y la ejecución de procedimientos almacenados mediante **ADO.NET** (`System.Data.SqlClient`). Referencia a `GestionCalificaciones.Models`.
* **`GestionCalificaciones.Models` (Capa de Entidades/DTOs):** Define las clases de dominio (`Estudiante`, `Calificacion`, `Materia`, modelos de respuesta). No tiene dependencias de otros proyectos.
* **`GestionCalificaciones.Utilities` (Capa Transversal):** Contiene utilidades como LoggerUtility para la escritura de excepciones generadas en la aplicación en archivos Logs de tipo texto.

### 2. Paquetes NuGet y librerías externas
* **Back-end:**
  * `Microsoft.AspNet.Mvc` (v5.2.9)
  * `Microsoft.AspNet.Razor` (v3.2.9)
  * `Microsoft.AspNet.WebPages` (v3.2.9)
  * `Newtonsoft.Json` (v13.0.3) — Serialización y deserialización de respuestas JSON.
* **Front-end:**
  * **Bootstrap** `[v5.2.3]` — Maquetación responsiva, modales y estilos de formularios.
  * **jQuery** `[v3.7.0]` — Manipulación del DOM y peticiones asíncronas (`fetch`).

---

## Orden de ejecución de los Scripts de Base de Datos

Los scripts SQL se encuentran diseñados para validar la existencia previa de objetos antes de crearlos y no dependen de rutas físicas locales. Deben ejecutarse en **SQL Server Management Studio (SSMS)** en el siguiente orden estricto:

1. **`01_CreacionBaseDatos.sql`**
   * Crea la base de datos `GestionCalificaciones` si no existe y establece el contexto de uso (`USE`).
2. **`02_DDL_CreacionTablasRestriccionesUnicidad.sql`**
   * Crea las tablas principales (`Estudiante`, `Calificacion`, `Materia`).
   * Define claves primarias (`IDENTITY`), claves foráneas, restricciones `UNIQUE`, valores `DEFAULT` y validaciones `CHECK` (rango de valores para el Sexo del Estudiante `M`, `F` y `O`).
3. **`03_ProcedimientoAlmacenado_CRUD_Estudiante.sql`**
   * Procedimiento almacenado para ejecutar CRUD de la tabla Estudiante. (Consultar, Insertar, Actualizar, Eliminar).
   * Implementa bloques `TRY...CATCH` para capturar excepciones y propagar mensajes controlados a la aplicación.
4. **`04_ProcedimientoAlmacenado_CRUD_Materia.sql`**
   * Procedimiento almacenado para ejecutar CRUD de la tabla Materia. (Consultar, Insertar, Actualizar, Eliminar).
   * Implementa bloques `TRY...CATCH` para capturar excepciones y propagar mensajes controlados a la aplicación.
5. **`05_ProcedimientoAlmacenado_CRUD_Calificacion.sql`**
   * Procedimiento almacenado para ejecutar CRUD de la tabla Calificacion. (Consultar, Insertar, Actualizar, Eliminar).
   * Implementa bloques `TRY...CATCH` para capturar excepciones y propagar mensajes controlados a la aplicación.
6. **`06_ProcedimientoAlmacenado_ConsultaNotaMinima.sql`**
   * Procedimiento almacenado que ejecuta una consulta SQL que permite obtener los estudiantes que tienen al menos una calificaciòn mayor o igual a 5.00, mostrando los datos del estudiante, la materia, el período y la nota.
7. **`07_InsertsDatosPrueba.sql`**
   * Inserta registros iniciales de prueba por cada tabla de negocio para facilitar la validación inmediata del sistema.

### Ubicación de Scripts

Los Scripts SQL de la base de datos están ubicados dentro del proyecto `GestionCalificaciones.Models`, específicamente en la carpeta denominada `ScriptsBD`.

---

## Configuración de la cadena de conexión

1. Abre la solución `AppGestionCalificaciones.sln` en **Visual Studio IDE**.
2. En el Explorador de Soluciones, abre el archivo **`Web.config`** ubicado en la raíz del proyecto web `AppGestionCalificaciones`.
3. Localiza la sección `<connectionStrings>` y actualiza el atributo `connectionString` con los datos de tu instancia local de SQL Server:

```xml
<connectionStrings>
  <add name="GestionCalificaciones" 
       connectionString="Data Source=[TU_SERVIDOR_SQL];Initial Catalog=GestionCalificaciones;Integrated Security=True;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

> **Nota:** Si utilizas autenticación de SQL Server en lugar de autenticación de Windows (`Integrated Security=True`), reemplaza este parámetro por `User ID=[tu_usuario];Password=[tu_contraseña];`.

---

## Decisiones técnicas relevantes

* **Arquitectura en Capas y ADO.NET:** Se separó la solución en proyectos independientes (`Models`, `Services`, `Utilities` y capa Web) para evitar que los controladores concentren lógica de negocio o acceso a datos. Se optó por ADO.NET con consultas parametrizadas (`SqlCommand` con `CommandType.StoredProcedure`) para prevenir inyección SQL, tener control total sobre la apertura/cierre de conexiones y maximizar el rendimiento.
* **Comunicación Asíncrona:** Aunque Razor renderiza la estructura inicial de las vistas, todas las operaciones CRUD se ejecutan mediante JavaScript (`fetch`) consumiendo endpoints que retornan `JsonResult`. Esto elimina recargas innecesarias de página y permite mostrar notificaciones de éxito o error únicamente tras confirmar la respuesta del servidor.
* **Integridad Referencial al Eliminar Estudiantes:** Al intentar eliminar un estudiante o una materia que posean calificaciones asociadas, se optó por informar al usuario de esta situación, de modo que sea el Usuario quien decida si se elimina todo en cascada (estudiante y calificaciones) o (materia y calificaciones), según sea el caso. De esta manera se busca evitar la pérdida accidental de información.
* **Manejo Centralizado de Errores y Seguridad:** Los procedimientos almacenados encapsulan las transacciones en bloques `TRY...CATCH`. En la aplicación se captura estas excepciones y se devuelven mensajes al front-end y se registran en archivos planos de Logs a través del Utilitario LoggerUtility.
* **Validación en Doble Capa:** Se implementaron validaciones de campos obligatorios, tipos de datos y rangos (ej. notas entre `0` y `10`) tanto en el cliente (HTML5/JavaScript) para mejorar la experiencia de usuario, como en el servidor (VB.NET y restricciones `CHECK` en SQL Server) para garantizar la integridad de los datos.
