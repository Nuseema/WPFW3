WPFW3 – Portfolio API
Student: Nuseema Hussein
Studentnummer: 25077716
Klas: Klas 3
Repository: https://github.com/Nuseema/WPFW3

1. Projectbeschrijving

Voor deze opdracht heb ik gekozen voor een ASP.NET Core Web API met Controllers.

De API wordt gebruikt als backend voor een portfoliosite. De gegevens worden opgeslagen in een SQL Server database met behulp van Entity Framework Core.


2. Gebruikte technieken

- .NET 10 (net10.0)
- ASP.NET Core Web API
- Controllers met [ApiController]
- Entity Framework Core 10
- SQL Server / SQL Server Express
- EF Core Migrations
- Swashbuckle.AspNetCore en Swagger UI
- Dependency Injection
- C#


3. Architectuur en mappenstructuur
Ik heb gekozen voor een meerlagenarchitectuur. De verantwoordelijkheden zijn verdeeld over de volgende mappen:
WPFW3/
├── Controllers/
│   ├── ProjectsController.cs
│   └── BlogPostsController.cs
├── Services/
│   ├── ProjectService.cs
│   └── BlogPostService.cs
├── Data/
│   └── PortfolioDbContext.cs
├── Models/
│   ├── Project.cs
│   └── BlogPost.cs
├── DTOs/
│   ├── ProjectDto.cs
│   ├── CreateProjectDto.cs
│   ├── UpdateProjectDto.cs
│   ├── BlogPostDto.cs
│   ├── CreateBlogPostDto.cs
│   └── UpdateBlogPostDto.cs
├── Migrations/
├── Properties/
├── Program.cs
├── appsettings.json
└── WPFW3.csproj

Controllers: ProjectsController en BlogPostsController ontvangen HTTP-requests, roepen de juiste service aan en bepalen de HTTP-response.

Services: ProjectService en BlogPostService bevatten de applicatielogica. Ze voeren de CRUD-bewerkingen uit via PortfolioDbContext en zetten gegevens om tussen DTO's en entiteiten.

Data: PortfolioDbContext is de EF Core DbContext. Deze bevat de DbSets Projects en BlogPosts en verzorgt de toegang tot SQL Server.

Models: Project en BlogPost zijn de EF Core-entiteiten die in de database worden opgeslagen.

DTOs: De Create- en Update-DTO's bepalen welke gegevens de client bij POST en PUT kan aanleveren. De uitvoer-DTO's bepalen welke gegevens de API terugstuurt. De client hoeft bij het aanmaken geen Id aan te leveren.

4. Werking van een request (Gebruikte voorbeeld: GET /api/Projects.)

1. De client verstuurt een GET-request via Swagger UI.
2. ProjectsController ontvangt het request via de route api/[controller].
3. De controller roept ProjectService.GetAllAsync() aan.
4. ProjectService vraagt de projecten op via PortfolioDbContext.Projects.
5. EF Core vertaalt de bewerking naar een databasequery voor SQL Server.
6. De service projecteert de gevonden entiteiten naar ProjectDto-objecten.
7. De controller retourneert de DTO's als JSON-response.

De blogpost-endpoints volgen dezelfde opbouw via BlogPostsController, BlogPostService, PortfolioDbContext.BlogPosts en BlogPostDto.

5. Databaseconfiguratie en EF Core
De applicatie gebruikt SQL Server. De connectionstring staat in appsettings.json onder ConnectionStrings:DefaultConnection. In de aangeleverde configuratie is dit SQL Server Express met de serverinstantie SQLEXPRESS en de database PortfolioDb.

De connectionstring in de aangeleverde versie is:
Server=.\SQLEXPRESS;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True
Deze configuratie werkt wanneer SQL Server Express lokaal is geïnstalleerd en de instantie SQLEXPRESS beschikbaar is. Als een andere SQL Server-instantie wordt gebruikt, moet de connectionstring daarop worden aangepast. Deel geen wachtwoorden of andere geheimen in de repository.

De database wordt aangemaakt en bijgewerkt met EF Core Migrations. In de repository staat de migratie InitialCreate. Deze migratie maakt de tabellen Projects en BlogPosts aan.

Voer vanuit de projectmap de volgende opdracht uit om de database bij te werken:
dotnet ef database update
Als dotnet ef nog niet beschikbaar is, installeer dan de EF Core CLI-tool:
dotnet tool install --global dotnet-ef
Als de tool al is geïnstalleerd, maar bijgewerkt moet worden:
dotnet tool update --global dotnet-ef

6. Applicatie starten
Benodigd:
- .NET 10 SDK
- SQL Server Express (of een passend geconfigureerde SQL Server)
- Een databaseverbinding die overeenkomt met DefaultConnection
Open een terminal in de map waarin WPFW3.csproj staat en voer uit:
dotnet restore
dotnet ef database update
dotnet run
Het HTTP-profiel in Properties/launchSettings.json gebruikt:
http://localhost:5278
Het HTTPS-profiel gebruikt:
https://localhost:7198
Swagger UI is in de Development-omgeving ingeschakeld. Open na het starten:
- http://localhost:5278/swagger (HTTP-profiel)
- https://localhost:7198/swagger (HTTPS-profiel, als dit profiel wordt gestart)
Als de applicatie een andere poort meldt in de terminal, gebruik dan de URL met die poort.
