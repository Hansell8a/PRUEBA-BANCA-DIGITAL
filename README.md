# BancaDigital API

## Descripción

BancaDigital API es una API REST desarrollada como parte de una prueba técnica utilizando **.NET 10** y siguiendo los principios de **Clean Architecture**. 
La API permite administrar clientes, cuentas bancarias y transacciones (depósitos y retiros), implementando reglas de negocio, manejo centralizado de excepciones y pruebas unitarias.

---

## Tecnologías utilizadas

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- xUnit
- Moq

---

## Arquitectura

El proyecto está organizado siguiendo los principios de **Clean Architecture**, separando las responsabilidades en diferentes capas.

```
BancaDigital
│
├── BancaDigital.API
│   ├── Controllers
│   └── Middlewares
│
├── BancaDigital.Application
│   ├── DTOs
│   ├── Interfaces
│   └── Services
│
├── BancaDigital.Domain
│   ├── Entities
│   ├── Enums
│   ├── Exceptions
│   └── Interfaces
│
├── BancaDigital.Infrastructure
│   ├── Persistence
│   ├── Configurations
│   └── Repositories
│
└── BancaDigital.Tests
```

---

## Características implementadas

- Gestión de clientes
- Creación de cuentas bancarias
- Generación automática de número de cuenta (ACC-YYYYMMDD-XXXX)
- Depósitos
- Retiros
- Consulta de cuentas
- Historial de transacciones
- Validaciones de negocio
- Manejo global de excepciones
- Respuestas estandarizadas de la API
- Pruebas unitarias

---

## Configuración del proyecto

### Restaurar dependencias

```bash
dotnet restore
```

### Crear la base de datos

```bash
dotnet ef database update --project BancaDigital.Infrastructure --startup-project BancaDigital.API
```

### Ejecutar la aplicación

```bash
dotnet run --project BancaDigital.API
```

---

## Ejecutar pruebas unitarias

```bash
dotnet test
```

Actualmente el proyecto cuenta con pruebas unitarias para:

- ClienteService
- CuentaBancariaService
- TransaccionService

---

## Endpoints principales

| Método | Endpoint | Descripción |
|---------|----------|-------------|
| POST | `/api/Clientes` | Crear cliente |
| POST | `/api/Cuentas` | Crear cuenta bancaria |
| GET | `/api/Cuentas/{numeroCuenta}` | Consultar cuenta |
| POST | `/api/Transacciones/deposito` | Realizar depósito |
| POST | `/api/Transacciones/retiro` | Realizar retiro |
| GET | `/api/Transacciones/{numeroCuenta}/transacciones` | Consultar historial |
