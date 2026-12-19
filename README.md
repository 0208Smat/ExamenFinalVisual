# SegundoParcial - API REST de Gestión de Reclamos

## 1. Descripción del proyecto

**SegundoParcial** es una API REST desarrollada en **Visual Basic .NET (.NET 8)** con **ASP.NET Core Web API**, **Entity Framework Core 8** y **SQL Server** para registrar, consultar y dar seguimiento a los reclamos presentados por los usuarios de una organización, administrando además las categorías y los estados de atención.

La solución implementa **Inyección de Dependencias**, **Migraciones de Entity Framework Core** con carga inicial de datos (*Seed Data*) y **Manejo Global Centralizado de Excepciones** (`Middleware` + `Exceptions`), respetando el flujo en capas:
`Controller -> Service -> Repository -> Entity Framework Core -> SQL Server`.

---

## 2. Tecnologías utilizadas

- **Visual Basic .NET (.NET 8)**
- **ASP.NET Core Web API 8.0**
- **Entity Framework Core 8.0.11** (`SqlServer`, `Tools`, `Design`)
- **Microsoft SQL Server**
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore` 6.6.2)
- **Bruno 4.2.0 & Postman v2.1** (Colecciones de prueba, orquestador CLI y reporte HTML interactivo)

---

## 3. Estructura completa del repositorio

```text
SegundoParcial/
├── .gitignore
├── SegundoParcial.sln
├── README.md
├── Scripts/
│   └── ReclamosDB.sql                               # Script SQL Server (BD, 3 tablas, FKs, UNIQUE y Seed Data)
├── Evidencias/
│   ├── SegundoParcial_Evidencias_Bruno.html         # Evidencia HTML interactiva con requests y responses
│   ├── SegundoParcial.postman_collection.json       # Colección exportada compatible con Postman v2.1
│   ├── Local.json                                   # Entorno importable para Bruno Desktop
│   └── SegundoParcial_BrunoCollection/              # Colección Bruno (.bru) + Orquestador CLI (run_tests.bat)
└── SegundoParcial/
    ├── Controllers/                                 # CategoriasController, EstadosController, ReclamosController
    ├── Services/                                    # Reglas de negocio y generación automática de NumeroReclamo
    ├── Repositories/                                # Acceso a datos con EF Core e Include()
    ├── Models/                                      # CategoriaReclamo, EstadoReclamo, Reclamo
    ├── DTOs/                                        # DTOs de entrada/salida y ErrorResponseDto
    ├── Data/                                        # ReclamosDbContext con Fluent API y HasData()
    ├── Migrations/                                  # Migración InitialCreate y ModelSnapshot en VB.NET
    ├── Exceptions/                                  # NotFoundException (404) y BusinessRuleException (409)
    ├── Middleware/                                  # ExceptionHandlingMiddleware (manejo global de errores HTTP)
    ├── Properties/launchSettings.json               # Configurado para abrir /swagger/index.html automáticamente
    ├── appsettings.json                             # Cadena de conexión "ReclamosDB"
    └── Program.vb                                   # Configuración de DI, DbContext, Middleware, CORS y Swagger
```

---

## 4. Descripción de los endpoints

### Gestión de Categorías (`/api/categorias`)
| Método | Ruta | Descripción | Códigos HTTP |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categorias` | **Endpoint 1:** Obtener todas las categorías activas | `200` |
| `GET` | `/api/categorias/{id}` | **Endpoint 2:** Consultar los datos de una categoría por ID | `200`, `404` |
| `POST` | `/api/categorias` | Registrar una nueva categoría | `201`, `400`, `409` |
| `PUT` | `/api/categorias/{id}` | Modificar datos o estado activo/inactivo de una categoría | `200`, `400`, `404`, `409` |

### Gestión de Estados (`/api/estados`)
| Método | Ruta | Descripción | Códigos HTTP |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/estados` | **Endpoint 3:** Obtener todos los estados disponibles | `200` |
| `GET` | `/api/estados/{id}` | **Endpoint 4:** Consultar un estado específico por ID | `200`, `404` |
| `POST` | `/api/estados` | Registrar un nuevo estado | `201`, `400`, `409` |

### Gestión de Reclamos (`/api/reclamos`)
| Método | Ruta | Descripción | Códigos HTTP |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/reclamos` | **Endpoint 5:** Registrar reclamo (valida categoría activa, bloquea envío manual de estado/fecha, genera `NumeroReclamo`, fecha actual y estado `Pendiente`) | `201`, `400`, `409` |
| `GET` | `/api/reclamos` | **Endpoint 6:** Listar todos los reclamos incluyendo `NombreCategoria` y `NombreEstado` | `200` |
| `GET` | `/api/reclamos/{id}` | **Endpoint 7:** Consultar el detalle completo de un reclamo por ID | `200`, `404` |
| `PUT` / `PATCH` | `/api/reclamos/{id}/estado` | Actualizar el estado de un reclamo durante su atención | `200`, `400`, `404`, `409` |

---

## 5. Instrucciones para configurar y ejecutar el proyecto

### Paso 1: Configurar cadena de conexión
En `SegundoParcial/appsettings.json`, verifique su instancia de SQL Server (`Server=localhost`, `Server=.\SQLEXPRESS` o `Server=(localdb)\mssqllocaldb`):

```json
"ConnectionStrings": {
  "ReclamosDB": "Server=localhost;Database=ReclamosDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Paso 2: Crear la base de datos y cargar el Seed Data (dos opciones)

- **Opción A — Mediante Migraciones de Entity Framework Core:**
  Abra la **Consola del Administrador de Paquetes** en Visual Studio y ejecute:
  ```powershell
  Update-Database
  ```
- **Opción B — Mediante Script SQL directo:**
  Abra `Scripts/ReclamosDB.sql` en **SQL Server Management Studio (SSMS)** y ejecútelo.

### Paso 3: Ejecutar en Visual Studio 2022
Abra `SegundoParcial.sln` y presione **F5**. El navegador se abrirá automáticamente en **`https://localhost:54628/swagger/index.html`**.

### Paso 4: Ejecutar pruebas y revisar evidencias
- **Evidencia HTML interactiva:** Abra `Evidencias/SegundoParcial_Evidencias_Bruno.html` en su navegador.
- **Bruno Desktop / CLI:** Abra la carpeta `Evidencias/SegundoParcial_BrunoCollection` en Bruno o ejecute `run_tests.bat`.
- **Postman:** Importe `Evidencias/SegundoParcial.postman_collection.json`.
