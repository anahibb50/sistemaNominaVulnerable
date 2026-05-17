# AutoNomina

AutoNomina es una API REST academica para gestionar nomina y asistencia en una empresa comercializadora de vehiculos. El proyecto fue preparado como laboratorio controlado para la materia de Desarrollo de Software Seguro: funciona de extremo a extremo, pero incluye vulnerabilidades intencionales de secretos y configuracion insegura para fines de demostracion.

## Tecnologias usadas

- .NET 9 / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Npgsql
- JWT
- Swagger
- Frontend con HTML, CSS y JavaScript puro

## Estructura actual

La solucion existente se mantiene sobre el proyecto `Sistema.Auto.Nomina.API`. No se creo una nueva solucion desde cero.

```text
SistemaAutoNomina/
├── Sistema.Auto.Nomina.API/
├── frontend/
├── README.md
├── README_VULNERABILIDADES.md
├── README_SOLUCION_SEGURA.md
├── .gitignore_malo_ejemplo.txt
└── .gitignore_seguro_ejemplo.txt
```

## Crear la base de datos PostgreSQL

1. Instala PostgreSQL localmente.
2. Crea la base de datos:

```sql
CREATE DATABASE autonomina_db;
```

## Configurar la cadena de conexion

La cadena de conexion de desarrollo esta en `Sistema.Auto.Nomina.API/appsettings.Development.json`.

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=autonomina_db;Username=postgres;Password=luna210605"
}
```

Esta exposicion es insegura y se deja asi solo para el laboratorio vulnerable controlado.

## Ejecutar migraciones

Si no tienes instalada la herramienta EF CLI:

```bash
dotnet tool install --global dotnet-ef
```

Si deseas generar o aplicar migraciones manualmente:

```bash
dotnet ef migrations add InitialCreate --project Sistema.Auto.Nomina.API
dotnet ef database update --project Sistema.Auto.Nomina.API
```

La API tambien aplica automaticamente las migraciones al iniciar con `context.Database.Migrate();`.

## Ejecutar la API

```bash
dotnet restore Sistema.Auto.Nomina.API/Sistema.Auto.Nomina.API.csproj
dotnet run --project Sistema.Auto.Nomina.API
```

Swagger queda disponible normalmente en:

- `https://localhost:7152/swagger`
- `http://localhost:5068/swagger`

## Abrir el frontend

1. Ajusta la constante `API_BASE_URL` en `frontend/app.js`.
2. Abre `frontend/index.html` en el navegador o despliegalo en un hosting estatico como Vercel.

Valor local sugerido:

```js
const API_BASE_URL = "https://localhost:7152";
```

## Usuarios de prueba

- Administrador
  - `username`: `admin1`
  - `password`: `Admin123`
  - `rol`: `ADMINISTRADOR`
- Empleado
  - `username`: `empleado1`
  - `password`: `Empleado123`
  - `rol`: `EMPLEADO`

## Endpoints disponibles

### Autenticacion

- `POST /api/auth/login`

### Empleado

- `GET /api/empleado/perfil`

### Asistencia

- `POST /api/asistencia/registrar`
- `GET /api/asistencia/mis-registros`

### Administracion

- `GET /api/admin/empleados`
- `PUT /api/admin/empleados/{id}/salario`
- `DELETE /api/admin/asistencias/{id}`
- `GET /api/admin/auditoria`
- `GET /api/admin/asistencias`

## Flujo general

1. El usuario inicia sesion en `POST /api/auth/login`.
2. La API valida credenciales, genera JWT y registra auditoria.
3. Los claims del token incluyen `id_usuario`, `username`, `rol` y `empleado_id`.
4. Los endpoints protegidos usan el rol para autorizar acciones.
5. Las acciones importantes se almacenan en la tabla `Auditorias`.

## Notas academicas

- La `SecretKey` esta hardcodeada a proposito.
- La cadena de conexion de desarrollo queda visible a proposito.
- Las contrasenas semilla estan en texto plano a proposito.
- Nada de esto debe replicarse en produccion.
