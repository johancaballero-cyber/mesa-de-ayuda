# Diseño relacional y decisiones

![Modelo relacional](diagrama.png)

La base tiene cinco tablas InnoDB. La relación categorías 1:N tickets permite cambiar el nombre de una categoría sin modificar las solicitudes. La clave `categoria_id` es obligatoria. La relación técnicos 1:N tickets es opcional desde el ticket (`tecnico_id` admite NULL). Un técnico puede estar inactivo y conservar sus solicitudes; su ID distingue nombres iguales. Las claves foráneas impiden referencias huérfanas.

Cada ticket tiene cero o muchos comentarios y cero o muchos cambios de estado. Ambos usan `ticket_id` obligatorio. Las fechas y motivos de cierre anterior permanecen en `cambios_estado`; el campo `fecha_cierre` de `tickets` solo representa el cierre vigente. Las fechas las asigna MySQL, no el usuario. `cambios_estado` y `comentarios` se consultan por fecha e ID. El estado inicial es Abierto; no se considera un cambio hasta que ocurre la primera transición. Se permite Abierto ↔ En atención, cualquiera de ellos → Cerrado si existe responsable activo, y Cerrado → En atención con motivo. La reapertura borra únicamente la fecha de cierre vigente y retira al responsable si ya no está activo. El motivo al cerrar representa la resolución.

`TicketService` valida las operaciones del lado servidor, abre conexiones por operación y utiliza parámetros SQL. Una transacción y bloqueo `SELECT ... FOR UPDATE` sobre el ticket coordinan las escrituras, incluida la comprobación de seguimiento al eliminar. La comprobación de técnico activo bloquea al técnico durante la operación. Se actualiza el estado e inserta su historial dentro de la misma transacción; si falla antes de confirmar, la transacción se revierte. Las FK sin borrado en cascada protegen los comentarios y cambios. Las páginas Razor presentan datos y llaman al servicio. `JOIN` y `LEFT JOIN` recuperan nombres actuales sin copiar nombres en tickets.

## Reportes

1. Carga pendiente por responsable. Pregunta: ¿qué técnicos tienen solicitudes pendientes y cuáles no tienen responsable? Usuario: coordinador de mesa de ayuda. Decisión: priorizar y redistribuir. Filtros: prioridad y categoría. Cuenta Abierto y En atención por responsable (incluye sin asignar e inactivos); total general = número de tickets que cumple el filtro. Detalle: ID, título, técnico, prioridad, estado y creación.
2. Resoluciones por categoría. Pregunta: ¿cuántos tickets actualmente cerrados hay por categoría y cuánto tiempo transcurrió hasta su cierre vigente? Usuario: supervisor. Decisión: identificar categorías a revisar. Filtro: categoría. Total y promedio aritmético de horas = suma de (fecha_cierre - fecha_creacion) / número de tickets cerrados filtrados. Incluye tiempo de reaperturas, no mide horas laborales ni tiempo efectivo de trabajo. El detalle incluye ambas fechas y horas transcurridas.

Los dos reportes consultan registros persistidos en cada generación. La vista usa una instantánea en memoria de los resultados generados, de modo que cambiar los controles no altera lo impreso hasta pulsar Generar reporte. CSS de impresión oculta la navegación, ajusta a A4 horizontal y repite los encabezados de tabla. No se requiere servidor PDF externo.
