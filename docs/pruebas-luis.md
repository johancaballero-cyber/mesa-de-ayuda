# Comprobaciones de Luis Quintero

Autor: Luis Quintero (GitHub: ldqr0106). Fecha de las pruebas: 19/12/2026.

## Entorno

- Windows, SDK .NET 10.0.401, MySQL 8 local con la base `mesa_ayuda_final` y los datos de muestra (100 tickets iniciales).
- Rama `feature/tecnicos-asignaciones`, creada desde `main` actualizado (hasta el PR #7 de Johan).

## Origen del código y mi participación

- El código de este PR proviene de un parche de referencia preparado con asistencia de IA, que apliqué con `git apply`. No lo escribí desde cero.
- Lo revisé (`git diff`), compilé sin errores con `dotnet build` y probé el comportamiento en la aplicación contra MySQL.
- Modificaciones propias al código de referencia: ninguna hasta esta fecha. Revisé `Tecnicos.razor`, `Tickets.razor`, `ITicketService.cs` y `TicketService.cs` y comprobé su comportamiento, pero no los modifiqué..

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

## Observaciones y limitaciones

- Al desactivar al técnico #5 en la prueba 2 lo reactivé antes de la prueba 3, porque un técnico inactivo no puede recibir asignaciones nuevas.
- Las pruebas se hicieron manualmente en el navegador; no hay pruebas automáticas.
- No encontré errores ni comportamientos inesperados en estas 8 pruebas.

## Datos de prueba que creé

Categoría `prueba luis` (ID 6), técnicos #5 y #6 y el ticket #101 (cerrado). Son datos ficticios de prueba.
