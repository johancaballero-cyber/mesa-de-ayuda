# Plan de pruebas y defensa

Ejecutar con la base nueva y los datos de muestra. Registrar resultados reales y capturas. Los siguientes valores son expectativas calculadas a partir del script, no resultados de una ejecución.

## Reportes (hacer primero, antes de modificar las muestras)

| Prueba | Selección | Resultado esperado |
|---|---|---|
| Reporte 1 | Alta, Hardware | 48 pendientes: 12 para Demo A, 12 para Demo B, 12 para Demo C (inactivo), 12 sin asignar. 24 Abierto, 24 En atención. |
| Reporte 1 sin coincidencias | Todas las prioridades, Muestra sin tickets | 0, mensaje sin coincidencias. |
| Reporte 2 | Hardware | 48 cerrados, 24 de 2 h y 24 de 4 h, promedio 3.00 h. |
| Reporte 2 sin coincidencias | Muestra sin tickets | 0, mensaje sin coincidencias. |
| Reporte 2 sin filtro | Todas | 50 cerrados, Hardware 48, Software 2, promedio 3.00 h. |

Para ambos reportes con 48 filas, generar vista y guardar PDF desde el botón. Revisar vista previa: si la configuración de impresión no genera más de una página, aumentar escala o añadir datos ficticios conocidos. Verificar las columnas, encabezados repetidos, criterio, total y detalle en todas las páginas. Guardar evidencias reales como `docs/evidencia/reporte-pendientes.pdf` y `docs/evidencia/reporte-resoluciones.pdf`. Para verificar la distinción de errores, detener temporalmente MySQL solo en el entorno de prueba, pulsar Generar y comprobar mensaje de error (no cero resultados); volver a iniciar MySQL.

## Flujo y reglas de negocio

| Caso | Acción | Esperado |
|---|---|---|
| Conteos iniciales | Abrir Tickets | Total 100; Abierto 26; En atención 24; Cerrado 50; pendientes 50. |
| Categoría independiente | Crear y renombrar una categoría; editar una existente usada | Los tickets muestran nombre nuevo. |
| Técnico independiente | Crear dos técnicos con mismo nombre, editar uno | IDs distintos; solo cambia el seleccionado. |
| Validación | Título o descripción en blanco, categoría o prioridad sin elegir | Rechazo, sin crear registro. |
| Crear y consultar | Crear ticket válido y elegir otro | ID, fecha y estado Abierto; detalle corresponde al elegido. |
| Edición | Editar uno y guardar | Mismo ID, no duplica, no cambia estado. |
| Filtros | Aplicar estado, categoría, responsable y búsqueda; retirar filtros | Lista filtrada, conteos generales constantes. |
| Asignación | Asignar, retirar, reasignar un técnico activo | Mismo ticket y datos, nombre actualizado. |
| Desactivación | Desactivar responsable existente | Se conserva asignación, no puede recibir tickets nuevos. |
| Cierre inválido | Intentar cerrar sin responsable o con inactivo | Rechazo, no crea historial. |
| Seguimiento inválido | Motivo vacío o mismo estado | Rechazo, no crea historial. |
| Comentarios | Agregar dos; intentar agregar espacios | Solo dos válidos, ordenados, no cambia estado. |
| Cierre válido | Asignar activo, cambiar a En atención, cerrar con resolución | Cierre vigente y cambios registrados. |
| Cerrado | Comentar; intentar editar/asignar | Comentario válido; edición/asignación no permitidas. |
| Reapertura activa | Reabrir con motivo | En atención, mismo ID, responsable conservado, fecha cierre nula, historial conservado. |
| Reapertura inactiva | Cerrar con activo, desactivarlo, reabrir | Queda sin asignar y se informa. |
| Segundo cierre | Reasignar activo y cerrar otra vez | Nueva fecha y motivo; cierres anteriores en historial. |
| Eliminar | Intentar eliminar ticket con historial o comentario | Rechazo. |
| Confirmar eliminación | Buscar Demo borrable; cancelar y luego confirmar | Cancelación conserva; confirmación elimina. |
| Persistencia | Detener y reiniciar app | Datos, ediciones, comentarios y cambios permanecen; eliminados no reaparecen. |

## Defensa (5 minutos por flujo)

Atención y seguimiento: crear ticket, asignar activo, comentar, cambiar a En atención, cerrar con motivo, reabrir y mostrar historial. Explicar desde `Tickets.razor` (`CambiarEstado`) → `ITicketService` → `TicketService.CambiarEstadoAsync` (bloqueo, validación, UPDATE, INSERT, COMMIT) → `Recargar`. Explicar por qué el historial y los comentarios están en tablas separadas.

Coordinación y reportes: crear/editar técnico, asignar o reasignar, mostrar filtro por técnico, generar reporte 1 con Alta/Hardware, interpretar resumen y guardar PDF. Explicar `Reportes.razor` (`Generar`) → `ObtenerTodosAsync` (JOIN y LEFT JOIN) → filtro y agrupación por ID → vista y PDF. El reporte 2 agrupa cerrados por categoría y calcula promedio de horas transcurridas.

## Git y Moodle

El ZIP de GitHub no contiene `.git`. Trabajar sobre el repositorio original clonado, copiar los cambios (sin reemplazar `.git`) y revisar `git status`/`git diff`. Para modalidad individual, la consigna exige tres commits relevantes posteriores al Hito 2; para pareja, dos PR propios por integrante. Los commits/PR deben ser contribuciones reales, realizadas y comprendidas por el estudiante. No crear el tag hasta terminar las pruebas y subir los cambios. Comandos de referencia, después de confirmar que la rama y el remoto son correctos:

```cmd
git status
git log --oneline -8
git push
git tag -a entrega-final -m "Entrega final Programación III"
git push origin entrega-final
```

Entregar en Moodle la URL del repositorio y el enlace de la versión etiquetada `entrega-final`, verificar permisos de acceso del docente y no mover el tag después de la entrega.
