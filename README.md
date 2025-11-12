# PromoManager (Clean Architecture) - .NET 8.0

Estructura lista para compilar con .NET 8.0 y abrir en Visual Studio 2022 o VS Code.

## Cómo compilar
```bash
dotnet build
dotnet run --project PromoManager.API
```

## Endpoints
- POST /api/coupons
- GET  /api/coupons
- GET  /api/coupons/{code}
- POST /api/coupons/{code}/deactivate
- DELETE /api/coupons/{code}
- GET  /api/coupons/{code}/validate
