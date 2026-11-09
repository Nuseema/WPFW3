<<<<<<< HEAD
# WPFW3 Portfolio API

Naam: Nuseema

Repository:https://github.com/Nuseema/WPFW3 


Project

Voor deze opdracht heb ik gekozen voor een ASP.NET Core Web API met Controllers.

De API wordt gebruikt als backend voor een portfoliosite. De gegevens worden opgeslagen in een SQL Server database met behulp van Entity Framework Core.

Ik heb gekozen voor een lagenstructuur:

Controllers

Services

Data

Models

DTOs

Hierdoor zijn de verantwoordelijkheden gescheiden:

- Controllers verwerken HTTP\-requests.
- Services bevatten de applicatielogica.
- De DbContext verzorgt de toegang tot de database.
- DTO's worden gebruikt voor gegevensuitwisseling.
- Models stellen de database\-entiteiten voor.


Gebruikte technieken

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server Express
- Swagger UI
- Dependency Injection


Database

De database wordt aangemaakt met Entity Framework Core migrations.

Gebruikte migration:

dotnet ef migrations add InitialCreate

Database aanmaken:

dotnet ef database update



Applicatie starten

1. Open de terminal in de projectmap.
2. Start de applicatie:

dotnet run

1. Open Swagger UI:

[http://localhost:5278/swagger]



Endpoints

Projects

- GET /api/Projects
- GET /api/Projects/\{id\}
- POST /api/Projects
- PUT /api/Projects/\{id\}
- DELETE /api/Projects/\{id\}

BlogPosts

- GET /api/BlogPosts
- GET /api/BlogPosts/\{id\}
- POST /api/BlogPosts
- PUT /api/BlogPosts/\{id\}
- DELETE /api/BlogPosts/\{id\}



 Structuur

Controllers:

│

├── ProjectsController

└── BlogPostsController

Services:

│

├── ProjectService

└── BlogPostService

Data:

│

└── PortfolioDbContext

Models:

│

├── Project

└── BlogPost

DTOs:


├── CreateProjectDto

├── UpdateProjectDto

├── ProjectDto

├── CreateBlogPostDto

├── UpdateBlogPostDto

└── BlogPostDto

