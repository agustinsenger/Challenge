# Challenge API de Ventas

## Descripción general
Esta API está diseñada para una web de ventas y permite consultar productos y sus detalles, incluyendo creación, actualización y eliminación de productos (solo para administradores). La API está desarrollada en **.NET 8**, siguiendo una arquitectura limpia basada en capas: Controller → Services → Repositories → DTOs.  

Se utilizó un archivo JSON (`products.json`) como fuente de datos temporal, simulando una base de datos para pruebas rápidas y demostraciones.  

---

## Endpoints principales (`ProductsController`)

| Endpoint | Método HTTP | Descripción | DTOs de entrada/salida |
|----------|------------|------------|----------------------|
| `/api/products` | GET | Lista todos los productos | `ProductDto[]` |
| `/api/products/{id}` | GET | Devuelve detalle de un producto específico | `ProductDto` |
| `/api/products/search?name=xxx` | GET | Buscar productos por nombre o palabra clave | `ProductDto[]` |
| `/api/products/category/{categoryId}` | GET | Listar productos por categoría | `ProductDto[]` |
| `/api/products` | POST | Crear un nuevo producto (solo admin) | `CreateProductDto` → `ProductDto` |
| `/api/products/{id}` | PUT | Actualizar datos de un producto | `UpdateProductDto` → `ProductDto` |
| `/api/products/{id}` | DELETE | Eliminar producto (solo admin) | Status 204 No Content |

---

## Instrucciones de configuración y ejecución

1. Instalar .NET 8 SDK desde: https://dotnet.microsoft.com/en-us/download/dotnet/8.0

2. Abrí una terminal en la carpeta raíz del proyecto (donde está la solución).

3. Ejecutá:
dotnet restore
dotnet build
dotnet run --project Challenge

4. Si esta todo OK vas a ver algo como:
Now listening on: http://localhost:5178

5. Acceder a la documentación automática (Swagger) en:
http://localhost:5178/swagger

6. Probar los endpoints usando Swagger UI o Postman.

7. Ejecutar los tests unitarios:
dotnet test

8. Ejecutar los tests con coverage:
# Ejecutar tests y recolectar cobertura (XPlat)
dotnet test Challenge.Tests/Challenge.Tests.csproj --configuration Release --collect:"XPlat Code Coverage" --results-directory ./TestResults

# Generar HTML a partir del resultado Cobertura
reportgenerator -reports:"./TestResults/*/coverage.cobertura.xml" -targetdir:"./coverage-report" -reporttypes:Html

# Abrir ./coverage-report/index.htm en el navegador

--- 

## Decisiones arquitectónicas clave

1. Separación en capas: Controller → Service → Repository → DTOs para mantener código limpio y escalable.

2. DTOs: Separan la capa de presentación de la de dominio, mejorando seguridad y consistencia.

3. JSON como fuente de datos: Facilita pruebas sin necesidad de base de datos real, simula escenarios de datos dinámicos.

4. Tests unitarios: xUnit + Moq para asegurar el correcto funcionamiento de Services y Controllers.

5. Swagger: Documentación automática de endpoints y DTOs, con códigos de respuesta y parámetros visibles.

---

## Estrategia técnica y herramientas modernas

1. Pila tecnológica: .NET 8, C#, xUnit, Moq, Entity Framework Core (simulado con JSON).

2. Herramientas GenAI: Copilot y ChatGPT se usaron para generar plantillas de Controllers, Services, Repositories, DTOs y tests, acelerando el desarrollo y garantizando consistencia.

3. Buenas prácticas: Arquitectura limpia, separación de responsabilidades, documentación clara, pruebas automatizadas y preparación para producción.