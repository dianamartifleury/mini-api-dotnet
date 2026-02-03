# Mini API REST en .NET

Proyecto backend desarrollado en **ASP.NET Core** que implementa una **API REST** con autenticación **JWT**, operaciones **CRUD** y arquitectura profesional orientada a buenas prácticas.

Este proyecto forma parte de mi portfolio y está pensado para demostrar conocimientos de backend, seguridad y estructura de aplicaciones en .NET.

---

## 🚀 Funcionalidades principales

- API REST con ASP.NET Core
- Autenticación y autorización mediante JWT
- Endpoints protegidos con `[Authorize]`
- CRUD completo de usuarios
- Validaciones de datos
- Datos en memoria (sin base de datos)
- Documentación interactiva con Swagger
- Tests unitarios con xUnit
- Separación de responsabilidades (Controllers, Services, Tests)

---

## 📌 Endpoints

### Autenticación
- **POST** `/api/auth/login`  
  Devuelve un token JWT para acceder a los endpoints protegidos.

### Salud del sistema
- **GET** `/api/health`  
  Endpoint para comprobar que la API está activa.

### Usuarios (protegidos)
- **GET** `/api/users`
- **POST** `/api/users`
- **PUT** `/api/users/{id}`
- **DELETE** `/api/users/{id}`

---

## 🛠️ Tecnologías utilizadas

- .NET / ASP.NET Core
- JWT (JSON Web Tokens)
- Swagger / OpenAPI
- xUnit (tests unitarios)
- Git / GitHub

---

## ▶️ Cómo ejecutar el proyecto

1. Clonar el repositorio
```bash
git clone https://github.com/TU_USUARIO/mini-api-dotnet.git
Ejecutar la API

dotnet run --project MiniApiDotnet/MiniApiDotnet.csproj
Abrir Swagger en el navegador

http://localhost:PUERTO/swagger
🧪 Ejecutar los tests
dotnet test
📈 Posibles mejoras futuras
Persistencia con base de datos (Entity Framework Core)

Gestión de roles (Admin / User)

Refresh tokens

Tests de integración

Despliegue en la nube

👩‍💻 Autora
Diana Marti Fleury
Desarrolladora Backend / Full Stack