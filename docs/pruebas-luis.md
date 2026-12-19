# Comprobaciones de Luis Quintero

Autor: Luis Quintero (GitHub: ldqr0106). Fecha de las pruebas: 19/12/2026.

## Entorno

- Windows, SDK .NET 10.0.401, MySQL 8 local con la base `mesa_ayuda_final` y los datos de muestra (100 tickets iniciales).
- PR 1: rama `feature/tecnicos-asignaciones` (PR #8, ya integrado en `main`).
- PR 2: rama `feature/reportes-pdf`, creada a partir de `main` con el PR #8 incluido.

## Origen del código y mi participación

- El código de este PR proviene de un parche de referencia preparado con asistencia de IA, que apliqué con `git apply`. No lo escribí desde cero.
- Lo revisé (`git diff`), compilé sin errores con `dotnet build` y probé el comportamiento en la aplicación contra MySQL.
- Modificaciones propias al código de referencia: ninguna hasta esta fecha. Comprobé su comportamiento en la aplicación, pero no modifiqué los archivos.

## Estado inicial comprobado

Al abrir Tickets: Total 100, Abierto 26, En atención 24, Cerrado 50, Pendientes 50.

## Pruebas del PR 1 (técnicos y asignación)

| # | Prueba | Resultado observado |
|---|---|---|
| 1 | Crear categoría | Se guardó la categoría `prueba luis` (ID 6) con el mensaje "Categoría guardada." Quedó en minúsculas porque así la escribí. |
| 2 | Crear y editar técnico | Creé "Tecnico Luis A" (ID 5, especialidad "pruebas", activo). Al editar el nombre a "Tecnico Luis A2" conservó el ID 5 y no se creó otra fila. |
| 3 | Crear ticket y asignar | Creé el ticket #101 "Prueba Luis 1" (categoría `prueba luis`, prioridad Media). Le asigné al técnico #5 y el detalle mostró "Responsable: #5 Tecnico Luis A2". |
| 4 | Filtrar por responsable | Con el filtro Responsable = #5, el listado mostró solo el ticket #101. |
| 5 | Desactivar técnico | Desactivé al técnico #5. El ticket #101 conservó la asignación y se mostró "(inactivo)". En el selector de asignar de otro ticket (#100) solo aparecieron los técnicos activos #1, #2 y #4. |
| 6 | Reasignar y retirar | Creé "Tecnico Luis B" (ID 6, activo). Reasigné el #101 al técnico #6 (aunque el anterior estaba inactivo) y después lo retiré: quedó "Sin asignar". |
| 7 | Cierre | Con el ticket sin responsable, intenté cerrarlo con motivo y se rechazó con el mensaje "Para cerrar, asigne primero un técnico activo." Los conteos no cambiaron. Luego asigné al técnico #6 y lo cerré con el motivo "Resuelto en prueba": mensaje "Estado actualizado correctamente.", Cerrado pasó de 50 a 51 y Pendientes de 51 a 50. El historial registró Abierto → Cerrado (19/12/2026 02:45:59). |
| 8 | Ticket cerrado | Con el #101 cerrado, el detalle mostró "Reabra el ticket para editar sus datos o responsable", sin selector de asignación ni botón de editar datos. Solo se ofrece la reapertura. |

## Pruebas del PR 2 (reportes y exportación a PDF)

Origen: igual que el PR 1, el código proviene de un parche de referencia con asistencia de IA aplicado con `git apply`; compilé con `dotnet build` y probé en la aplicación contra MySQL. No modifiqué el código.

| # | Prueba | Resultado observado |
|---|---|---|
| 9 | Reporte 1, Prioridad Alta y categoría Hardware | Criterio mostrado en pantalla. Total de tickets: 48 (Abierto 24 y En atención 24). El resumen por responsable mostró Sin asignar, #1, #2 y #3 (inactivo), con 12 tickets cada uno. |
| 10 | PDF del reporte 1 | Con "Imprimir / guardar PDF" y destino Guardar como PDF, A4 horizontal, se generó `docs/evidencia/reporte-pendientes.pdf` (4 páginas). Incluye criterio, total, resumen, y los encabezados de la tabla se repiten en cada página. |
| 11 | Reporte 2, categoría Hardware | Criterio "Cerrados · Categoría: Hardware". Total de tickets: 48, promedio general 3.00 h, resumen por categoría y detalle por ticket con creación, cierre y horas. |
| 12 | PDF del reporte 2 | Se generó `docs/evidencia/reporte-resoluciones.pdf` (3 páginas, A4 horizontal), con criterio, total, promedio, resumen y encabezados repetidos. |
| 13 | Reporte 1 sin coincidencias | Con categoría `Muestra sin tickets`: criterio "Pendientes · Prioridad: Todas · Categoría: Muestra sin tickets", Total de tickets: 0 y el mensaje "No hay coincidencias para el criterio aplicado." |
| 14 | Reporte 2 sin coincidencias | Con la misma categoría: criterio "Cerrados · Categoría: Muestra sin tickets", Total de tickets: 0 y el mismo mensaje de que no hay coincidencias. |

Interpretación: en el reporte 1 los 48 tickets de prioridad Alta y categoría Hardware están repartidos por igual entre cuatro responsables (incluido uno inactivo y los sin asignar). En el reporte 2 los 48 tickets cerrados de Hardware tienen un promedio de 3.00 h entre creación y cierre.

## Observaciones y limitaciones

- Al desactivar al técnico #5 en la prueba 2 lo reactivé antes de la prueba 3, porque un técnico inactivo no puede recibir asignaciones nuevas.
- Las pruebas se hicieron manualmente en el navegador; no hay pruebas automáticas.
- No encontré errores ni comportamientos inesperados en las 14 pruebas.
- Los PDF se generan con la función de impresión del navegador; no hay generación de PDF en el servidor.

## Datos de prueba que creé

Categoría `prueba luis` (ID 6), técnicos #5 y #6 y el ticket #101 (cerrado). Son datos ficticios de prueba.
