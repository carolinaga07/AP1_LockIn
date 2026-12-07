# LOCK-IN
## Sistema de Gestión de Casilleros

## Credenciales de inicio de sesion 

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | EnelAlmonte@gmail.com | er2026sis |
| Bibliotecario |EnelAlmonte1@gmail.com| er2026sis |
| Estudiante |  EnelAlmonte10@gmail.com | er2026sis |


### Descripción del proyecto

**Lock-In** es una aplicación web diseñada para facilitar la administración y el control de casilleros dentro de una institución educativa.

El sistema permite que los estudiantes soliciten casilleros y que el personal administrativo gestione las solicitudes, asignaciones, entregas de llaves, inspecciones, mantenimientos y devoluciones.

Su propósito principal es **automatizar la gestión de casilleros**, mantener un registro organizado de las operaciones y facilitar el seguimiento de cada casillero durante su utilización.

---

## 1. Roles del sistema

Lock-In cuenta con tres tipos de usuarios:

### Administrador

Tiene acceso a las funcionalidades administrativas del sistema, incluyendo la gestión de usuarios, casilleros, solicitudes, asignaciones, inspecciones y mantenimientos.

### Bibliotecario

Es responsable de gestionar las operaciones relacionadas con los casilleros, como revisar solicitudes, realizar asignaciones, entregar llaves y registrar devoluciones.

También puede gestionar inspecciones, mantenimientos e incidentes relacionados con las llaves.

### Estudiante

Puede registrarse, iniciar sesión, solicitar un casillero, consultar el estado de sus solicitudes y recibir notificaciones sobre los procesos relacionados con su cuenta.

---

## 2. Funcionalidades principales

### 2.1. Gestión de casilleros

Este módulo permite registrar, consultar y administrar los casilleros de la institución.

Cada casillero tiene un número de identificación, una ubicación, un estado de disponibilidad y una condición física.

**Estados de disponibilidad:**

- Disponible: puede asignarse a un estudiante.
- Ocupado: se encuentra asignado.
- Inaccesible: no puede utilizarse normalmente.

**Condiciones físicas:**

- Bueno.
- Regular.
- Deteriorado.
- Inaccesible.

El administrador puede registrar nuevos casilleros, modificar su información y consultar su disponibilidad.

### 2.2. Solicitudes de casilleros

Los estudiantes pueden solicitar un casillero desde su cuenta.

Una vez registrada, la solicitud queda pendiente de revisión por parte del personal autorizado.

El administrador o bibliotecario puede aprobarla o rechazarla.

**Estados de las solicitudes:**

- Pendiente.
- Aprobada.
- Rechazada.
- Cancelada.

El estudiante puede consultar el estado de sus solicitudes desde el sistema.

### 2.3. Asignación y entrega de llaves

Después de aprobar una solicitud, el personal autorizado puede realizar la asignación del casillero.

Durante este proceso se registra:

- El estudiante.
- El casillero asignado.
- La llave correspondiente.
- La fecha de entrega.
- La fecha de devolución.

Las asignaciones pueden encontrarse en los siguientes estados:

- PendienteEntrega: la asignación está registrada, pero todavía no se ha completado la entrega.
- Activa: el estudiante tiene el casillero asignado.
- Finalizada: el proceso de asignación ha concluido.

### 2.4. Inspecciones

Este módulo permite registrar revisiones del estado físico de los casilleros.

El personal autorizado puede seleccionar un casillero, registrar sus condiciones y documentar cualquier problema encontrado.

Las inspecciones pueden estar pendientes, en proceso, completadas o canceladas.

Su finalidad es mantener un seguimiento de las condiciones de los casilleros e identificar aquellos que requieren mantenimiento.

### 2.5. Mantenimientos

Permite registrar y dar seguimiento a las reparaciones o intervenciones realizadas en los casilleros.

El personal puede indicar el casillero afectado, el responsable, la descripción del problema y las fechas relacionadas con el mantenimiento.

Los mantenimientos pueden estar asociados a inspecciones previamente realizadas.

### 2.6. Pérdida de llaves

Cuando un estudiante pierde una llave, el personal autorizado puede registrar el incidente en el sistema.

Lock-In conserva información sobre la pérdida, incluyendo la asignación relacionada, el número de pérdida y el monto de la penalización.

### 2.7. Integración con Registro.API

Lock-In se comunica con una aplicación externa denominada **Registro.API**, encargada de administrar las penalizaciones económicas por pérdida de llaves.

Cuando se registra una pérdida, Lock-In envía la información correspondiente a la API.

Registro.API permite:

- Registrar penalizaciones.
- Consultar penalizaciones.
- Buscar penalizaciones por matrícula.
- Marcar penalizaciones como pagadas.
- Anular penalizaciones.

Ambos sistemas funcionan de manera independiente y se comunican mediante una API REST.

### 2.8. Finalización de asignaciones

Cuando un estudiante deja de utilizar su casillero, el personal autorizado puede finalizar la asignación.

Este proceso permite registrar la devolución y actualizar la información relacionada con el casillero y su llave.

Si el casillero se encuentra en condiciones adecuadas y no existen restricciones administrativas, puede quedar disponible para una nueva asignación.

### 2.9. Notificaciones

El sistema dispone de notificaciones para informar a los usuarios sobre eventos importantes.

Por ejemplo:

- Registro de una nueva solicitud.
- Aprobación de una solicitud.
- Actualizaciones relacionadas con los procesos administrativos.

Los usuarios pueden consultar sus notificaciones y marcarlas como leídas.

### 2.10. Dashboard

Lock-In cuenta con un panel principal que permite consultar información general del sistema.

Este módulo facilita la supervisión de las operaciones y proporciona una visión resumida de la gestión de casilleros.

### 2.11. Administración de usuarios

El administrador dispone de un módulo para consultar y gestionar los usuarios registrados en la aplicación.

El sistema utiliza roles para determinar qué funcionalidades puede utilizar cada usuario.

---

## 3. Manual básico de uso

### Paso 1. Registrar un estudiante

El estudiante accede a la página de registro, completa sus datos y crea una cuenta.

Posteriormente, puede iniciar sesión para utilizar las funcionalidades disponibles.

### Paso 2. Solicitar un casillero

El estudiante entra al módulo de solicitudes y registra una nueva solicitud.

El sistema almacena la información para su posterior evaluación.

### Paso 3. Aprobar la solicitud

El administrador o bibliotecario accede al módulo de gestión de solicitudes.

Desde allí puede revisar las solicitudes pendientes y aprobarlas o rechazarlas.

### Paso 4. Asignar el casillero

Después de aprobar la solicitud, el personal autorizado gestiona la asignación del casillero y su llave.

La asignación permite llevar un control del estudiante responsable y las fechas correspondientes.

### Paso 5. Entregar la llave

Cuando se realiza la entrega, se actualiza el estado correspondiente de la asignación y la llave.

El casillero pasa a estar ocupado mientras se encuentra asignado.

### Paso 6. Registrar inspecciones o mantenimientos

Si se detecta algún problema físico, el personal puede registrar una inspección.

Cuando sea necesario, también puede registrar un mantenimiento para documentar la intervención realizada.

### Paso 7. Registrar una pérdida de llave

Si el estudiante pierde una llave, el personal autorizado registra la pérdida.

Lock-In procesa la información y la comunica a Registro.API para administrar la penalización correspondiente.

### Paso 8. Finalizar la asignación

Cuando el estudiante devuelve el casillero, el personal autorizado registra la finalización de la asignación.

El sistema actualiza los registros correspondientes para mantener el control de la disponibilidad.

---

## 4. Flujo general del sistema

```text
REGISTRO DEL ESTUDIANTE
          |
          v
SOLICITUD DE CASILLERO
          |
          v
REVISIÓN DE SOLICITUD
          |
     +----+----+
     |         |
  APROBADA  RECHAZADA
     |
     v
ASIGNACIÓN DE CASILLERO
     |
     v
ENTREGA DE LLAVE
     |
     v
USO DEL CASILLERO
     |
     +-------------------------+
     |                         |
     v                         v
INSPECCIÓN / MANTENIMIENTO   PÉRDIDA DE LLAVE
                               |
                               v
                         REGISTRO.API
                               |
                               v
                          PENALIZACIÓN
     |
     v
DEVOLUCIÓN DEL CASILLERO
     |
     v
FINALIZACIÓN DE ASIGNACIÓN
```

---

## 5. Tecnologías utilizadas

El proyecto fue desarrollado utilizando:

- C#.
- ASP.NET Core.
- Blazor Interactive Server.
- Entity Framework Core.
- ASP.NET Core Identity.
- SQL Server.
- SQLite para Registro.API.
- Bootstrap.
- QuickGrid.
- API REST.
- Visual Studio.
- Git y GitHub.

---

## 6. Objetivo del sistema

Lock-In busca proporcionar una solución organizada y eficiente para la administración de casilleros institucionales.

Mediante la digitalización de los procesos, permite reducir el trabajo manual, mejorar el control de disponibilidad, mantener registros de las asignaciones y facilitar el seguimiento de incidentes.

La integración con Registro.API amplía sus funcionalidades al permitir la gestión independiente de las penalizaciones por pérdida de llaves.


## Integración con Registro.API

Lock-In incorpora una integración con Registro.API,
un servicio REST independiente encargado de gestionar
las penalizaciones económicas por pérdida de llaves.

### Funcionamiento

Cuando un estudiante pierde una llave, el personal
autorizado registra el incidente en Lock-In.

El sistema almacena la información de la pérdida
y la envía a Registro.API mediante solicitudes HTTP.

Registro.API procesa la información y registra
la penalización en su propia base de datos SQLite.

### Operaciones disponibles

| Método | Endpoint | Descripción |
|---|---|---|
| GET | /api/penalizaciones | Consultar penalizaciones |
| GET | /api/penalizaciones/{id} | Consultar por ID |
| GET | /api/penalizaciones/matricula/{matricula} | Buscar por matrícula |
| POST | /api/penalizaciones | Registrar penalización |
| PATCH | /api/penalizaciones/{id}/pagar | Registrar pago |
| PATCH | /api/penalizaciones/{id}/anular | Anular penalización |

### Seguridad

La comunicación con Registro.API está protegida
mediante una clave de acceso enviada en la
cabecera X-API-Key.

### Independencia de los sistemas

Lock-In utiliza SQL Server como base de datos principal,
mientras que Registro.API utiliza SQLite.

Ambos sistemas funcionan de manera independiente
y se comunican mediante una API REST.

## Diagrama de base de datos

La base de datos de Lock-In está alojada en Azure SQL Database
y utiliza SQL Server como sistema de gestión.

El siguiente diagrama entidad-relación representa las tablas
del sistema, sus atributos, claves primarias y relaciones.

![Diagrama entidad-relación de Lock-In](docs/diagrama-base-datos.png)

