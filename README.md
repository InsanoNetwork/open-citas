# CitasMVC — API de Gestión de Citas para Negocios Locales

API REST en .NET 8 para gestionar citas, empleados, servicios y precios en negocios locales (peluquerías, consultorios, spas, etc.).

## Stack

- **.NET 8** Web API
- **Entity Framework Core** + SQLite (MVP)
- **Swagger/OpenAPI** para documentación interactiva

## Ejecutar

```bash
cd CitasAPI
dotnet run
```

La API arranca en `http://localhost:5000` con Swagger UI disponible en `/swagger`.

## Endpoints principales

### Negocios
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/businesses` | Crear negocio |
| GET | `/api/businesses` | Listar negocios |
| GET | `/api/businesses/{id}` | Detalle de negocio |
| POST | `/api/businesses/{id}/staff` | Crear empleado |
| POST | `/api/businesses/{id}/services` | Crear servicio |
| POST | `/api/businesses/{id}/customers` | Crear cliente |

### Citas
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/businesses/{id}/appointments` | Crear cita |
| GET | `/api/businesses/{id}/appointments?from=&to=` | Listar por rango |
| GET | `/api/businesses/{id}/appointments/{aid}` | Detalle de cita |
| POST | `/api/businesses/{id}/appointments/availability` | Consultar disponibilidad |
| PUT | `/api/businesses/{id}/appointments/{aid}/reschedule` | Reprogramar |
| PUT | `/api/businesses/{id}/appointments/{aid}/cancel` | Cancelar |
| PUT | `/api/businesses/{id}/appointments/{aid}/confirm` | Confirmar |
| PUT | `/api/businesses/{id}/appointments/{aid}/complete` | Completar |
| PUT | `/api/businesses/{id}/appointments/{aid}/noshow` | Marcar no-show |

### Precios
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/businesses/{id}/pricing/quote` | Cotizar precio |
| GET | `/api/businesses/{id}/pricing/rules` | Listar reglas de precio |
| POST | `/api/businesses/{id}/pricing/rules` | Crear regla |
| PUT | `/api/businesses/{id}/pricing/rules/{rid}` | Actualizar regla |
| DELETE | `/api/businesses/{id}/pricing/rules/{rid}` | Eliminar regla |

## Calculadora de precios

El sistema permite configurar reglas de precios:

- **Multiplicador por empleado** (ej. senior = 1.5x)
- **Recargos** por día u hora (ej. +20% fines de semana)
- **Descuentos** porcentuales o fijos
- **IVA** incluido en el cálculo

El endpoint `/pricing/quote` devuelve un desglose completo antes de crear la cita.

## Ciclo de vida de una cita

```
Pendiente → Confirmada → Completada
    ↓           ↓
Cancelada   No-show
    ↑
Reprogramada (crea nueva cita vinculada)
```

## Para la vista (Astro, fase 2)

El API ya incluye CORS habilitado para cualquier origen, listo para consumir desde la landing o app móvil.
