---
name: testing-citas-api
description: Test the CitasAPI appointment management endpoints end-to-end. Use when verifying API changes to appointments, pricing, availability, or business CRUD.
---

# Testing CitasAPI

## Prerequisites

- .NET 8 SDK installed (`$HOME/.dotnet`)
- Export PATH: `export DOTNET_ROOT=$HOME/.dotnet && export PATH=$PATH:$HOME/.dotnet:$HOME/.dotnet/tools`

## Setup

```bash
cd CitasAPI
rm -f citas.db  # Fresh database for each test run
dotnet run --urls "http://localhost:5000"
```

The API auto-migrates on startup (creates SQLite DB + tables).

## API Structure

All endpoints are nested under `/api/businesses/{businessId}/...`:

- `POST /api/businesses` — create business first
- `POST /api/businesses/{id}/services` — then services
- `POST /api/businesses/{id}/staff` — then staff (link services via `serviceIds`)
- `POST /api/businesses/{id}/customers` — then customers
- `POST /api/businesses/{id}/appointments` — create appointments
- `POST /api/businesses/{id}/appointments/availability` — check available slots
- `POST /api/businesses/{id}/pricing/quote` — get price quote with breakdown
- `POST /api/businesses/{id}/pricing/rules` — create price rules

## Testing Order (Dependencies)

1. Create Business
2. Create Service (needs businessId)
3. Create Staff with `serviceIds` (needs service)
4. Create Customer (needs businessId)
5. Now you can create appointments, check availability, get quotes

## Key Behaviors to Test

### Appointment State Machine
```
Pending → Confirmed → Completed
    ↓           ↓
Cancelled    NoShow
    ↑
Rescheduled (creates new linked appointment)
```

- PUT `.../appointments/{id}/confirm` — only works on Pending
- PUT `.../appointments/{id}/complete` — only works on Confirmed
- PUT `.../appointments/{id}/reschedule` — fails on Cancelled/Completed
- PUT `.../appointments/{id}/cancel` — fails if already cancelled

### Pricing Calculator
- Base formula: `Service.BasePrice × Staff.PriceMultiplier`
- PriceRules can add surcharges or discounts based on day of week / time of day
- IVA (16%) applied last
- Use `/pricing/quote` to verify math without creating appointment

### Availability
- Returns 15-min spaced slots for the given date
- Validates: business hours, staff work hours, staff work days, existing appointments
- Cancelled and Rescheduled appointments do NOT block slots

### Double-booking Prevention
- Creating an appointment at an already-occupied slot returns HTTP 400 with "conflicto"

## Common Issues

- **Circular JSON reference**: If returning raw entity objects with navigation properties, ensure `ReferenceHandler.IgnoreCycles` is set in Program.cs JSON options.
- **Staff not showing availability**: Verify the staff has `serviceIds` linked and that the `workDays` field includes the queried day (ISO format: 1=Mon..7=Sun).
- **Weekend surcharge not applying**: PriceRule `applicableDays` uses ISO days (6=Sat, 7=Sun), not .NET DayOfWeek.

## Swagger UI

Available at `http://localhost:5000/swagger` for interactive testing.

## No Secrets Needed

This API has no authentication in the MVP. No secrets or tokens required for testing.
