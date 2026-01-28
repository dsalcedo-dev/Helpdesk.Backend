# Helpdesk Backend API

Backend REST API para la gestión de tickets de soporte técnico, desarrollado con **ASP.NET Core** siguiendo principios de **Clean Architecture**.

Este proyecto demuestra buenas prácticas de diseño, separación de responsabilidades y uso de tecnologías comunes en entornos profesionales de backend.

---

## Objetivo del proyecto

Simular un sistema real de **Helpdesk**, permitiendo la creación, consulta, actualización y eliminación de tickets, como se utiliza en áreas de soporte IT y atención a usuarios.

---

## Tecnologías utilizadas

- **.NET 8 – ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server**
- **FluentValidation**
- **Swagger / OpenAPI**
- **Clean Architecture**

---

## Arquitectura

El proyecto está estructurado siguiendo **Clean Architecture**, separando responsabilidades en capas claras:

Helpdesk.API → Controllers y configuración
Helpdesk.Application → DTOs, servicios y validaciones
Helpdesk.Domain → Entidades y enums
Helpdesk.Infrastructure → EF Core, DbContext y servicios


Esta separación permite:
- Escalabilidad
- Mantenibilidad
- Facilidad para pruebas
- Bajo acoplamiento

---

## Funcionalidades

- Crear tickets de soporte  
- Consultar todos los tickets  
- Consultar ticket por ID  
- Actualizar tickets  
- Eliminar tickets  
- Validación de datos con FluentValidation  
- Documentación automática con Swagger  

---

## Endpoints principales

| Método | Endpoint | Descripción |
|------|--------|------------|
| GET | `/api/tickets` | Obtener todos los tickets |
| GET | `/api/tickets/{id}` | Obtener ticket por ID |
| POST | `/api/tickets` | Crear un nuevo ticket |
| PUT | `/api/tickets/{id}` | Actualizar un ticket |
| DELETE | `/api/tickets/{id}` | Eliminar un ticket |

---

## Ejecución del proyecto

1. Configurar la cadena de conexión en `appsettings.json`
2. Ejecutar migraciones de Entity Framework
3. Ejecutar el proyecto
4. Acceder a Swagger desde el navegador

---

## Buenas prácticas aplicadas

- Separación clara de capas
- Uso de DTOs para evitar exponer entidades
- Servicios desacoplados mediante interfaces
- Validaciones centralizadas
- Código preparado para escalar y extender

---

## Autor

**Daniel Salcedo**  
Ingeniero en Ciencias Computacionales  
Enfoque en Backend .NET y desarrollo de APIs

---

## Notas finales

Este proyecto forma parte de mi **portafolio profesional** y está enfocado en demostrar habilidades reales de desarrollo backend utilizadas en entornos laborales.

