# Sistema de Mesa de Ayuda — Proyecto final (Programación III)

Aplicación Blazor Web App (.NET 10, Interactive Server) con MySQL mediante ADO.NET / MySqlConnector 3.0.0. Se conserva el proyecto de consola de los hitos anteriores como antecedente; el proyecto de inicio de la versión final es `MesaAyuda.Web`.

## 1. Requisitos

- SDK .NET 10 (`dotnet --version`), Visual Studio compatible o terminal CMD/PowerShell.
- MySQL 8.0.16 o superior (se recomienda 8.4), servidor iniciado; MySQL Workbench opcional.
- Conexión inicial a NuGet para restaurar paquetes. No se necesita conexión a internet para usar la aplicación local después de restaurarlos.

## 2. Preparar MySQL

1. En Workbench, conectarse a MySQL, abrir `database/crear_base.sql` y ejecutar todo el script. Crea `mesa_ayuda_final` sin modificar `mesa_ayuda_db` de los hitos anteriores.
2. Abrir y ejecutar `database/datos_muestra.sql` una sola vez, en la base nueva, para cargar 100 tickets ficticios, 4 técnicos y casos de prueba. No repetir en una base que ya contenga esos datos.
3. Crear un usuario local desde Workbench, por ejemplo `mesa_app`, con permisos SELECT, INSERT, UPDATE y DELETE sobre `mesa_ayuda_final.*`. Elegir una contraseña propia; no subirla a GitHub. Para una prueba local puede utilizarse otro usuario MySQL existente con permisos suficientes.
4. Desde CMD abierto en la raíz del repositorio, ejecutar (sustituir `TU_USUARIO` y `TU_CONTRASEÑA` por los datos locales):

```cmd
dotnet user-secrets set "ConnectionStrings:MySqlConnection" "Server=localhost;Port=3306;Database=mesa_ayuda_final;User=TU_USUARIO;Password=TU_CONTRASEÑA;" --project MesaAyuda.Web
```

Los secretos se guardan fuera del repositorio y se cargan en el entorno Development. No poner contraseñas en appsettings.json. Para otro entorno, configurar la variable `ConnectionStrings__MySqlConnection` de forma segura.

## 3. Compilar y ejecutar

```cmd
dotnet restore MesaAyuda.Web/MesaAyuda.Web.csproj
dotnet build MesaAyuda.Web/MesaAyuda.Web.csproj
dotnet run --project MesaAyuda.Web --launch-profile http
```

Abrir `http://localhost:5285` en el navegador (o la URL indicada en la consola). En Visual Studio, abrir `mesa-de-ayuda.sln`, establecer `MesaAyuda.Web` como proyecto de inicio y ejecutar. Si hay errores, revisar la versión de SDK, MySQL iniciado, permisos, base y configuración del secreto.

## 4. Funciones y reglas

- Tickets: creación con ID y fecha automáticos; título, descripción, categoría y prioridad obligatorios; búsqueda, filtros por estado/categoría/técnico; edición del seleccionado y conteos generales.
- Categorías: alta, consulta y edición independientes. No se eliminan.
- Técnicos: alta, consulta, edición y desactivación; nombres duplicados se distinguen por ID. Un técnico activo puede recibir asignaciones y uno inactivo conserva las existentes.
- Asignación: un ticket tiene cero o un responsable. Puede retirarse o cambiarse mientras no esté cerrado.
- Estados: Abierto (inicial), En atención y Cerrado. Cambiar a otro estado requiere motivo; cerrar exige responsable activo y motivo de resolución. Reabrir lleva a En atención y exige motivo. Conserva historial y comentarios; si el responsable está inactivo, se retira. No se edita ni reasigna un ticket cerrado sin reabrirlo.
- Comentarios: múltiples, con fecha automática, incluso estando cerrado; no modifican el estado. No se editan o eliminan por separado.
- Eliminación: requiere confirmación; si hay comentarios o cambios de estado, se rechaza para conservar el historial.
- Reportes: pendientes por responsable (prioridad/categoría) y resoluciones por categoría (categoría). Pulsar Generar reporte y después Imprimir / guardar PDF. En Chrome/Edge seleccionar Guardar como PDF, A4 horizontal, desactivar encabezados y pies del navegador si se desea. No cambiar de reporte sin generar de nuevo.

## 5. Organización

- `MesaAyuda.Web/Models`: modelos y opciones válidas.
- `MesaAyuda.Web/Services`: interfaz y servicio con SQL parametrizado, validaciones, transacciones y acceso a MySQL.
- `MesaAyuda.Web/Components/Pages`: vistas Blazor de inicio, tickets, técnicos, categorías y reportes.
- `database`: esquema y datos ficticios.
- `docs`: diagrama relacional, justificación y plan de comprobación/defensa.

## 6. Mejoras respecto a la versión del ZIP de Hito 2

Se mantiene Blazor/MySQL, el registro, edición, consulta, cierre, eliminación confirmada y conteos. Se recupera la prioridad que existía en la consola y se añade mantenimiento de categorías, técnicos, asignaciones, estado intermedio, comentarios, reapertura, historial persistente, filtros adicionales y reportes. Se corrige la falta de enlaces de navegación hacia tickets, la edición de solicitudes cerradas y la eliminación sin reglas de conservación. La retroalimentación específica del docente no estaba incluida en el ZIP: contrastarla antes de entregar.

## 7. Documentación y evidencia

- [Modelo relacional](docs/diagrama.svg) y [justificación](docs/diseno.md).
- [Comprobaciones, reportes y defensa](docs/pruebas-y-defensa.md).
- [Hito 0](hito-0.md), [Hito 1](hito-1.md) y [guía anterior](guia-exposicion.md), conservados como antecedentes.

## 8. Limitaciones y comprobaciones pendientes

Aplicación académica local sin autenticación ni autorización por roles; no publicar en internet sin implementar seguridad adicional. Los reportes cargan datos completos y agrupan en memoria, adecuado para el volumen de prueba. No hay migración automática de datos del Hito 2. Las fechas de operaciones corresponden a la hora del servidor MySQL. La exportación depende de la función de impresión del navegador. Antes de etiquetar la versión final, ambos integrantes deben comprobar el flujo integrado, los dos reportes y sus PDF en el equipo de entrega. Los PDF de evidencia deben obtenerse de la aplicación en funcionamiento.


## 9. Apoyo utilizado

La integración se realizó tomando como referencia código preparado con asistencia de IA. Los PR identifican las modificaciones integradas por cada integrante; cada uno debe revisar, adaptar, probar y poder explicar las funcionalidades de su flujo. La entrega debe ajustarse a las reglas de asistencia permitida por el docente.
