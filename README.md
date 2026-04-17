# Autos Frontend (.NET 10 MVC + Bulma)

Frontend independiente en **ASP.NET Core MVC** que consume la API de Autos mediante **HttpClient** y utiliza **Bulma CSS** para la interfaz.

## Tecnologías

- .NET 10 (`net10.0`)
- ASP.NET Core MVC
- Bulma CSS
- jQuery (solo para validaciones cliente)

## Estructura

```text
autos-frontend/
├─ src/
│  └─ Autos.Web/
│     ├─ Controllers/
│     ├─ Models/
│     ├─ Services/
│     ├─ Settings/
│     ├─ Views/
│     ├─ wwwroot/
│     ├─ Program.cs
│     ├─ appsettings.json
│     └─ Autos.Web.csproj
└─ .gitignore
```

## Configuración por ambiente

La URL base de la API se configura en:

- `src/Autos.Web/appsettings.json`
- `src/Autos.Web/appsettings.Development.json`

Ejemplo:

```json
"ApiSettings": {
  "BaseUrl": "https://localhost:7001/"
}
```

## Ejecución local

```bash
cd src/Autos.Web
dotnet restore
dotnet build
dotnet run
```

Normalmente abrirá en algo similar a:

- `https://localhost:7101`
- `http://localhost:5101`

## Qué consume del backend

Este frontend utiliza los siguientes endpoints:

- `GET    /api/autos`
- `GET    /api/autos/{id}`
- `POST   /api/autos`
- `PUT    /api/autos/{id}`
- `DELETE /api/autos/{id}`

## Buenas prácticas aplicadas

- Separación frontend/backend
- Consumo desacoplado con servicio `AutosApiClient`
- Validaciones de servidor y cliente
- Mensajes de éxito/error con `TempData`
- URL de API configurable por ambiente
- Interfaz sin Bootstrap, usando Bulma
- Accesibilidad básica en formularios y tablas

## Git

Este paquete queda listo para subir a un repositorio público.

```bash
git init
git add .
git commit -m "feat: autos frontend mvc"
git branch -M main
git remote add origin <URL-DEL-REPOSITORIO>
git push -u origin main
```
