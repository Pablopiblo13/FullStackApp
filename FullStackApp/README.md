# InventoryHub

Aplicación full-stack de inventario con Blazor WebAssembly y una Minimal API ASP.NET Core.

## Ejecutar

1. Inicia el servidor:
   ```bash
   dotnet run --project FullStackApp/ServerApp/ServerApp.csproj --launch-profile http
   ```
2. Inicia el cliente:
   ```bash
   dotnet run --project FullStackApp/ClientApp/ClientApp.csproj --launch-profile http
   ```
3. Abre `http://localhost:5251/fetchproducts`.

La API se ejecuta en `http://localhost:5112` y expone `GET /api/productlist`.

## Validación

```bash
dotnet build FullStackApp/FullStackSolution.sln
curl http://localhost:5112/api/productlist
```
