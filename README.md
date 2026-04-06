**1. Grupo B:**
* Adrian Morales Robles
* Cheryl Robles Quesada
* Horacio Porras Marin
* Marypaz Vargas Arce


<br>**2. Repositorio:**
https://github.com/adrianmr27/PracticaProgramada4GrupoB

<br>**3. Especificación básica del proyecto:**

**a) Arquitectura**
* El proyecto utiliza una arquitectura por capas con separación de responsabilidades:
  * **EjemploAPI (tipo Web API):** capa de presentación/exposición HTTP. Contiene controladores (PersonaController, EstudianteController, etc.), configuración (Program.cs), Swagger/OpenAPI y middleware (ExceptionHandlingMiddleware).
  * **EjemploAPI.BLL (tipo Class Library):** capa de lógica de negocio. Define servicios e interfaces que orquestan las operaciones (PersonaServicio, EstudianteServicio y sus contratos).
  * **EjemploAPI.DLL (tipo Class Library):** capa de acceso a datos y entidades (espacios de nombres MiPrimeraAPI.DAL). Contiene modelos de dominio (Persona, Estudiante) y repositorios en memoria (PersonaRepositorio, EstudianteRepositorio).
  * **EjemploAPIMVC (tipo Web con MVC):** cliente que consume la API mediante IHttpClientFactory (cliente nombrado hacia la API de estudiantes) y vistas MVC.

**b) Libraries / paquetes NuGet utilizados**
* En la solución se usan principalmente:
  * Swashbuckle.AspNetCore (documentación Swagger/OpenAPI).
  * Swashbuckle.AspNetCore.Filters (ejemplos y filtros para Swagger).

**c) Principios SOLID + Patrones utilizados**
* **Principios SOLID:**
  * **S (Single Responsibility):** cada capa tiene un rol claro (API = HTTP; BLL = servicios; DAL = datos y entidades). A nivel de clase, controladores, servicios y repositorios se separan; como matiz, PersonaRepositorio combina lista en memoria y una llamada HTTP en GetPersonas, lo que diluye un poco el principio en ese método.
  * **O (Open/Closed):** se puede extender con nuevas implementaciones de las interfaces de servicio/repositorio sin reescribir toda la API.
  * **L (Liskov):** las implementaciones concretas cumplen los contratos definidos por las interfaces.
  * **I (Interface Segregation):** contratos específicos (IPersonaServicio, IEstudianteServicio, IPersonaRepositorio, IEstudianteRepositorio) evitan depender de interfaces demasiado grandes.
  * **D (Dependency Inversion):** los controladores y servicios dependen de abstracciones; la resolución se hace por inyección de dependencias en Program.cs.
* **Patrones:**
  * **Repository Pattern:** encapsula el acceso a datos en PersonaRepositorio y EstudianteRepositorio.
  * **Service Layer Pattern:** centraliza la orquestación en PersonaServicio y EstudianteServicio.
  * **Dependency Injection:** registro en Program.cs (AddScoped) para desacoplar componentes.
  * **Middleware Pattern:** manejo transversal de excepciones con ExceptionHandlingMiddleware (respuestas tipo Problem Details).
  * **HTTP API Client (factory):** en EjemploAPIMVC, consumo de la API con IHttpClientFactory y cliente configurado por nombre.
