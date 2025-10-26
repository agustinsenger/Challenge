# prompts.md

Este archivo documenta los prompts utilizados con herramientas de IA durante el desarrollo del challenge técnico.

La IA se utilizó como soporte para aumentar productividad y validar buenas prácticas; sin embargo,
todas las decisiones de arquitectura, diseño y calidad del código fueron tomadas por mí.

---

## Prompt #1 — Organización del proyecto y recomendaciones iniciales
**Herramienta:** ChatGPT (GPT-5)  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Estoy por desarrollar una api para una web de ventas, la cual me tiene que permitir consultar productos y los detalles de los mismos que se iran detallando más adelante. ¿Qué cosas puedo tener en cuenta o ir avanzando antes de comenzar con el desarrollo para tener una mejor organizacion del proyecto?”

**Uso en el proyecto:**
Aportó recomendaciones generales de estructura y organización del trabajo para generar un buen flujo de desarrollo.

---

## Prompt #2 — Estructura de capas para API .NET 8
**Herramienta:** ChatGPT (GPT-5)  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Quiero una plantilla base para una API en .NET 8 con capas de Controller, Servicios y Repositorios…””

**Uso en el proyecto:**
Me ayudó a definir la estructura inicial de la solución. Me recomendo esta estructura de carpetas y capas para organizar el proyecto.
src/
 ?? Challenge.Api           ? Controllers, DI, Swagger
 ?? Challenge.Application   ? Interfaces (IServices), DTOs, lógica de negocio
 ?? Challenge.Infrastructure? Repositorios, EF Core, DB Context
 ?? Challenge.Domain        ? Entidades
tests/
 ?? Challenge.Tests         ? Unit Tests (xUnit + Moq)
 La cual adapte para mi proyecto.

---

## Prompt #3 — Buenas prácticas para desarrollo de APIs RESTful	
**Herramienta:** ChatGPT (GPT-5)  
**Fecha:** 25/10/2025  
**Prompt original:**
> “¿Cuáles son las buenas prácticas que debo seguir al desarrollar una API RESTful en .NET 8?”

**Uso en el proyecto:**
Proporcionó recomendaciones clave para:
- Diseño de endpoints RESTful con status codes y versionado
- Arquitectura por capas, principios SOLID, patrones Repository y Services
- Seguridad con JWT, validaciones y sanitización de inputs
- Logging estructurado y middleware de manejo de errores
- Health Checks y observabilidad
- Testing (unitario e integración)
- Gestión de datos (EF Core, paginación, caching)
- Despliegue con configuración por ambiente

Estas prácticas se implementaron o planearon para asegurar que la API sea escalable, mantenible y segura.

---

## Prompt #4 — Ejemplos de métodos para la API de productos
**Herramienta:** ChatGPT (GPT-5)  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Estoy desarrollando una API para una web de ventas. Podrías darme ejemplos de métodos que me podrían pedir desde la web para consultar y detallar los productos disponibles, incluyendo la información que debería retornar cada endpoint?”

**Uso en el proyecto:**
Me ayudó a definir los posibles endpoints y métodos de la API, así como los datos que deberían devolver. Esto sirvió para planificar la estructura de Controllers, Services y Repositories, y los DTOs asociados.  

### Ejemplos de métodos / endpoints sugeridos:

| Endpoint | Método HTTP | Descripción | Respuesta esperada |
|----------|------------|------------|------------------|
| `/api/products` | GET | Lista todos los productos disponibles | Array de objetos con `{ Id, Name, Price, Stock, Category }` |
| `/api/products/{id}` | GET | Devuelve detalle de un producto específico | Objeto `{ Id, Name, Description, Price, Stock, Category, Images }` |
| `/api/products/search?name=xxx` | GET | Buscar productos por nombre o palabra clave | Array de productos que coincidan |
| `/api/products/category/{categoryId}` | GET | Listar productos por categoría | Array de productos filtrados |
| `/api/products` | POST | Crear un nuevo producto (solo admin) | Objeto del producto creado con Id asignado |
| `/api/products/{id}` | PUT | Actualizar datos de un producto | Objeto actualizado |
| `/api/products/{id}` | DELETE | Eliminar producto (solo admin) | Status 204 No Content si se eliminó |

**Notas adicionales:**
- Se recomienda usar **DTOs** para exponer solo la información necesaria, evitando exponer entidades directamente.
- Soporte para **paginación** y **filtros** en endpoints de lista (`/api/products`).
- Mantener consistencia de **status codes** (200, 201, 204, 400, 404, 500) según resultado.
- Preparar endpoints para posibles mejoras futuras: precios con descuentos, inventario en tiempo real, imágenes, reseñas de usuarios.

Este prompt sirvió para planificar la implementación de los Controllers, Services y Repositories, asegurando que la API soporte los requerimientos típicos de una web de ventas.

---

## Prompt #5 — Creacion de Controller
**Herramienta:** Copilot  
**Prompt original:**
> “En el controller de mi aplicacion creame la clase `ProductsController` con la siguiente lista de metodos”
| Endpoint | Método HTTP | Descripción | Respuesta esperada |
|----------|------------|------------|------------------|
| `/api/products` | GET | Lista todos los productos disponibles | Array de objetos con `{ Id, Name, Price, Stock, Category }` |
| `/api/products/{id}` | GET | Devuelve detalle de un producto específico | Objeto `{ Id, Name, Description, Price, Stock, Category, Images }` |
| `/api/products/search?name=xxx` | GET | Buscar productos por nombre o palabra clave | Array de productos que coincidan |
| `/api/products/category/{categoryId}` | GET | Listar productos por categoría | Array de productos filtrados |
| `/api/products` | POST | Crear un nuevo producto (solo admin) | Objeto del producto creado con Id asignado |
| `/api/products/{id}` | PUT | Actualizar datos de un producto | Objeto actualizado |
| `/api/products/{id}` | DELETE | Eliminar producto (solo admin) | Status 204 No Content si se eliminó |

**Uso en el proyecto:**
Este prompt sirvió para guiar la implementación del `ProductsController` y asegurar que los endpoints de la API cumplan con los requerimientos típicos de una web de ventas.

---

## Prompt #6 — Creación de Services e implementación
**Herramienta:** Copilot  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Crea la capa de Services para mi aplicación, incluyendo la interfaz `IProductService` y su implementación `ProductService`, con todos los métodos necesarios para que el `ProductsController` pueda consumirlos en lugar de usar datos hardcodeados. Los métodos deben corresponder a los endpoints definidos en el Controller: listar productos, obtener por id, buscar por nombre, filtrar por categoría, crear, actualizar y eliminar productos.”

**Uso en el proyecto:**
Este prompt sirvió para generar la capa de Services y su implementación, asegurando que:
- La lógica de negocio se mantenga separada de los Controllers.  
- Los Controllers consuman los métodos del Service en lugar de datos hardcodeados, manteniendo la arquitectura limpia.  
- Se establezca la interfaz `IProductService` para facilitar pruebas unitarias y futuras implementaciones.  
- Todos los métodos necesarios para los endpoints del `ProductsController` estén disponibles y correctamente implementados.

Además, permitió planificar la interacción entre **Controllers → Services → Repositories**, manteniendo consistencia con la arquitectura por capas y principios SOLID.

---

## Prompt #7 — Creación de DTOs
**Herramienta:** Copilot  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Crea las clases necesarias para los DTOs que se utilizan en el `ProductsController`, `IProductService` y `ProductService`. Todas las clases deben ir dentro de la carpeta `Dtos` y reflejar los datos que se exponen y reciben en cada endpoint: listar productos, obtener detalle, buscar, filtrar, crear, actualizar y eliminar productos.”

**Uso en el proyecto:**
Este prompt sirvió para generar las clases DTO (Data Transfer Objects) necesarias en la aplicación, asegurando que:

- La información que se expone al cliente esté separada de las entidades de dominio.  
- Los Controllers y Services trabajen con DTOs en lugar de entidades directamente, manteniendo la arquitectura limpia.  
- Cada endpoint tenga su DTO correspondiente (`ProductDto`, `CreateProductDto`, `UpdateProductDto`, etc.).  
- Facilita la validación de datos y futuras modificaciones sin afectar la capa de dominio.  
- Mejora la consistencia y la claridad de la API, así como la preparación para pruebas unitarias y documentación en Swagger.

---

## Prompt #8 — Creación de Repositories e integración con Services
**Herramienta:** Copilot  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Crea la capa de Repositories para mi aplicación, incluyendo las interfaces (`IProductRepository`) y sus implementaciones (`ProductRepository`) utilizando Entity Framework Core. Asegúrate de que todos los métodos necesarios para que los `ProductService` consuman los datos estén implementados: listar productos, obtener por id, buscar por nombre, filtrar por categoría, crear, actualizar y eliminar productos.”

**Uso en el proyecto:**
Este prompt sirvió para generar la capa de Repositories e integrarla correctamente con los Services, asegurando que:

- La lógica de acceso a datos esté completamente separada de la capa de negocio y los Controllers.  
- Los Services consuman los métodos de los Repositories, manteniendo la arquitectura limpia y consistente con principios SOLID.  
- Se utilice **Entity Framework Core** para la interacción con la base de datos, incluyendo consultas, filtrado, creación, actualización y eliminación de registros.  
- Se establezcan interfaces (`IProductRepository`) para facilitar pruebas unitarias y posibles implementaciones alternativas en el futuro.  
- La API tenga un flujo claro de **Controller → Service → Repository → DbContext**, listo para escalar y mantener fácilmente.  

---

## Prompt #9 — Repositorios con datos desde JSON
**Herramienta:** Copilot  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Modifica la capa de Repositories para que los métodos de `ProductRepository` no devuelvan datos hardcodeados, sino que lean la información desde un archivo JSON (`products.json`) ubicado en la carpeta `Data` del proyecto. Cada método (listar, obtener por id, buscar por nombre, filtrar por categoría) debe procesar los datos del JSON y devolver los objetos correspondientes.”

**Uso en el proyecto:**
Este prompt sirvió para actualizar la capa de Repositories y asegurar que:

- La lógica de acceso a datos funcione con un **archivo JSON como fuente de datos**, simulando una base de datos sin necesidad de configurar un motor real.  
- Los métodos del `ProductRepository` devuelvan datos dinámicos, más cercanos a un escenario real de API.  
- Se mantenga la arquitectura limpia: Controllers → Services → Repositories, sin hardcodear datos en ninguna capa superior.  
- Facilita pruebas y demostraciones de la API, ya que se puede modificar el archivo JSON para simular diferentes escenarios sin tocar el código.  
- Prepara el proyecto para una futura migración a base de datos real sin cambiar la interfaz del Repository ni los Services.

---

## Prompt #10 — Creación de Tests Unitarios
**Herramienta:** Copilot  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Crea tests unitarios para mi aplicación utilizando xUnit y Moq. Los tests deben cubrir los métodos de `ProductService` y `ProductsController`, incluyendo listar productos, obtener por id, buscar por nombre, filtrar por categoría, crear, actualizar y eliminar productos. Simula las dependencias usando Moq para los Repositories y verifica que los Services y Controllers se comporten correctamente.”

**Uso en el proyecto:**
Este prompt sirvió para generar los tests unitarios de la API, asegurando que:

- Los métodos del `ProductService` y `ProductsController` funcionen correctamente en diferentes escenarios.  
- Se puedan simular las dependencias (`IProductRepository`) usando **Moq**, permitiendo pruebas aisladas de la lógica de negocio.  
- Se verifique que los Controllers consumen los Services correctamente y que los Services interactúan adecuadamente con los Repositories.  
- La API tenga cobertura de pruebas básica, facilitando el mantenimiento y detección temprana de errores.  
- Se establezca una base sólida para agregar más tests a medida que el proyecto crezca, garantizando calidad y estabilidad.

---

## Prompt #11 — Creación del proyecto de tests Challenge.Tests
**Herramienta:** Copilot  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Crea un proyecto de tests llamado `Challenge.Tests` dentro de la solución, con todas las referencias necesarias para ejecutar los tests unitarios de la API. Asegúrate de incluir referencias a los proyectos de la solución (`Challenge.Application`, `Challenge.Domain`) y a las librerías de test como xUnit, Moq y Microsoft.NET.Test.Sdk.”

**Uso en el proyecto:**
Este prompt sirvió para generar el proyecto de tests `Challenge.Tests` y asegurar que:

- Todos los tests unitarios de `Services` y `Controllers` tengan un lugar organizado y separado del código de producción.  
- El proyecto de tests tenga las referencias necesarias para compilar y ejecutar correctamente:
  - **Proyectos de la solución** (`Challenge.Application`, `Challenge.Domain`)  
  - **Paquetes de testing** (`xUnit`, `Moq`, `Microsoft.NET.Test.Sdk`)  
- Mantener la arquitectura limpia y profesional, permitiendo aislar los tests del código de producción y facilitando la integración con CI/CD.  
- Proporciona un entorno confiable para validar la lógica de negocio y el comportamiento de la API, garantizando calidad y estabilidad en el proyecto.

---

## Prompt #12 — Integración de Swagger y documentación automática
**Herramienta:** Copilot  
**Fecha:** 25/10/2025  
**Prompt original:**
> “Integra Swagger en mi proyecto de API en .NET 8 para generar documentación automática de todos los endpoints. Configura Swagger para que muestre los métodos del `ProductsController`, sus parámetros, los DTOs de entrada y salida, y los códigos de respuesta posibles. Asegúrate de que esté disponible al ejecutar la API en modo desarrollo.”

**Uso en el proyecto:**
Este prompt sirvió para integrar la documentación automática de la API usando **Swagger**, asegurando que:

- Todos los endpoints del `ProductsController` estén documentados de forma clara y visual.  
- Los DTOs de entrada y salida se reflejen correctamente, mostrando qué datos se requieren y qué devuelve cada endpoint.  
- Se puedan visualizar los códigos de respuesta (`200`, `201`, `204`, `400`, `404`, `500`) directamente desde la interfaz de Swagger.  
- Facilita la interacción y pruebas manuales de la API, permitiendo a evaluadores o frontend developers probar los endpoints sin necesidad de Postman u otra herramienta.  
- Mejora la presentación profesional de la API para el challenge, mostrando que sigue buenas prácticas de documentación y estándar RESTful.

**Notas adicionales:**
- Se configuró Swagger solo en **modo desarrollo** para no exponer documentación sensible en producción.  
- La documentación se actualiza automáticamente al agregar nuevos Controllers o DTOs, manteniendo consistencia y ahorro de tiempo.

---

