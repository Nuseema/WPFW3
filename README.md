# WPFW3 – Portfolio

**Student:** Nuseema Hussein  
**Studentnummer:** 25077716  
**Klas:** Klas 3  
**Repository:** https://github.com/Nuseema/WPFW3

## 1. Projectbeschrijving

Voor dit project heb ik een portfoliosite ontwikkeld met een ASP.NET Core Web API als backend en React als frontend.

De applicatie maakt het mogelijk om projecten en blogposts te bekijken en te beheren. De gegevens worden opgeslagen in een SQL Server-database met behulp van Entity Framework Core.

De applicatie bevat gebruikersregistratie, inloggen en autorisatie op basis van rollen. Bezoekers kunnen de inhoud bekijken. Gebruikers met de rol Editor of Admin kunnen projecten en blogposts aanmaken, bewerken en verwijderen.

## 2. Gebruikte technieken

### Backend
- .NET 10
- ASP.NET Core Web API
- Controllers met `[ApiController]`
- Entity Framework Core 10
- SQL Server / SQL Server Express
- EF Core Migrations
- ASP.NET Core Identity
- Cookie-authenticatie
- Autorisatie met rollen
- Dependency Injection
- Swagger UI
- C#

### Frontend
- React
- Vite
- JavaScript
- React Router
- CSS
- Fetch API

### Testen
- xUnit
- Microsoft.AspNetCore.Mvc.Testing
- Entity Framework Core SQLite
- WebApplicationFactory
- Coverlet
- ReportGenerator

## 3. Architectuur en mappenstructuur

Het project gebruikt een meerlagenarchitectuur. De verantwoordelijkheden zijn verdeeld over verschillende mappen.

### Backend

- **Controllers:** ontvangen HTTP-requests en bepalen de HTTP-responses.
- **Services:** bevatten de applicatielogica en voeren CRUD-bewerkingen uit.
- **Data:** bevat de Entity Framework Core DbContext.
- **Models:** bevatten de database-entiteiten.
- **DTOs:** bepalen welke gegevens de API ontvangt en terugstuurt.
- **Migrations:** bevatten wijzigingen aan het databaseschema.

### Frontend

De React-frontend staat in de map `frontend`.

- **api:** bevat functies voor communicatie met de backend.
- **components:** bevat herbruikbare React-componenten.
- **context:** bevat de authenticatiestatus via AuthContext.
- **pages:** bevat de pagina's van de applicatie.

### Tests

De integratietests staan in het project `WPFW3.Tests`.

De tests controleren onder andere de API-endpoints, authenticatie, autorisatie en CRUD-bewerkingen.

## 4. API en endpoints

De API gebruikt de volgende routes.

### Projecten

| Methode | Endpoint | Beschrijving | Toegang |
|---|---|---|---|
| GET | `/api/projects` | Alle projecten ophalen | Iedereen |
| GET | `/api/projects/{id}` | Eén project ophalen | Iedereen |
| POST | `/api/projects` | Project aanmaken | Editor, Admin |
| PUT | `/api/projects/{id}` | Project wijzigen | Editor, Admin |
| DELETE | `/api/projects/{id}` | Project verwijderen | Editor, Admin |

### Blogposts

| Methode | Endpoint | Beschrijving | Toegang |
|---|---|---|---|
| GET | `/api/blogposts` | Alle blogposts ophalen | Iedereen |
| GET | `/api/blogposts/{id}` | Eén blogpost ophalen | Iedereen |
| POST | `/api/blogposts` | Blogpost aanmaken | Editor, Admin |
| PUT | `/api/blogposts/{id}` | Blogpost wijzigen | Editor, Admin |
| DELETE | `/api/blogposts/{id}` | Blogpost verwijderen | Editor, Admin |

### Authenticatie

| Methode | Endpoint | Beschrijving | Toegang |
|---|---|---|---|
| POST | `/api/auth/register` | Account registreren | Iedereen |
| POST | `/api/auth/login` | Inloggen | Iedereen |
| GET | `/api/auth/me` | Huidige gebruiker ophalen | Ingelogde gebruiker |
| POST | `/api/auth/logout` | Uitloggen | Ingelogde gebruiker |

## 5. Authenticatie en rollen

Voor gebruikersbeheer wordt ASP.NET Core Identity gebruikt.

Gebruikers kunnen een account registreren met een e-mailadres en wachtwoord. Na registratie krijgt een nieuwe gebruiker automatisch de rol `Gast`.

Er zijn drie rollen:

- **Gast:** mag projecten en blogposts bekijken.
- **Editor:** mag projecten en blogposts bekijken, aanmaken, wijzigen en verwijderen.
- **Admin:** mag projecten en blogposts bekijken, aanmaken, wijzigen en verwijderen.

De API beveiligt schrijf- en verwijderacties met `[Authorize(Roles = "Editor,Admin")]`.

De GET-acties zijn openbaar toegankelijk.

### Cookie-authenticatie

Na succesvol inloggen wordt een authenticatiecookie aangemaakt.

De cookie gebruikt onder andere:
- HttpOnly, zodat JavaScript de cookie niet kan uitlezen.
- SameSite=Lax.
- SecurePolicy SameAsRequest voor de lokale ontwikkelomgeving.

De frontend gebruikt `credentials: 'include'` bij API-requests. Hierdoor wordt de authenticatiecookie meegestuurd.

Wachtwoorden en authenticatiegegevens worden niet opgeslagen in localStorage of sessionStorage.

### Testaccounts

In de Development-omgeving worden testaccounts voor Editor en Admin aangemaakt via configuratie en User Secrets.

De e-mailadressen en wachtwoorden worden niet in de repository opgeslagen.

Voorbeeld van configuratie via User Secrets:

```powershell
dotnet user-secrets init

dotnet user-secrets set "Seed:EditorEmail" "editor@example.com"
dotnet user-secrets set "Seed:EditorPassword" "VulHierEenSterkWachtwoordIn"

dotnet user-secrets set "Seed:AdminEmail" "admin@example.com"
dotnet user-secrets set "Seed:AdminPassword" "VulHierEenAnderSterkWachtwoordIn"
```

Gebruik eigen testgegevens en deel deze niet in GitHub.

## 6. Databaseconfiguratie en EF Core

De applicatie gebruikt SQL Server Express.

De standaarddatabase heet `PortfolioDb`.

De connectionstring staat in `appsettings.json` onder `ConnectionStrings:DefaultConnection`.

Voor de lokale ontwikkelomgeving wordt de volgende configuratie gebruikt:

```text
Server=.\SQLEXPRESS;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True
```

Deze configuratie werkt wanneer SQL Server Express lokaal is geïnstalleerd en de instantie `SQLEXPRESS` beschikbaar is.

### Migrations

De repository bevat de volgende migraties:

- InitialCreate
- AddIdentityToPortfolio
- UpdatePortfolioModels
- AddIdentity

De migraties maken en wijzigen de tabellen voor projecten, blogposts en ASP.NET Core Identity.

Om de database bij te werken:

```powershell
dotnet ef database update
```

Als `dotnet ef` nog niet is geïnstalleerd:

```powershell
dotnet tool install --global dotnet-ef
```

Als de tool al bestaat:

```powershell
dotnet tool update --global dotnet-ef
```

## 7. Invoervalidatie

De DTO's gebruiken Data Annotations om invoer te controleren.

De API controleert onder andere:
- Verplichte velden.
- Maximale en minimale tekstlengtes.
- Geldigheid van URL's.
- Geldigheid van e-mailadressen en wachtwoorden bij registratie.

Ongeldige requests worden afgewezen met HTTP 400 Bad Request.

De frontend toont de ontvangen validatiefouten bij de bijbehorende invoervelden.

## 8. Frontend en React Router

De frontend is ontwikkeld met React en Vite.

De frontend gebruikt React Router voor de navigatie.

De belangrijkste routes zijn:

| Route | Beschrijving |
|---|---|
| `/` | Doorsturen naar projecten |
| `/projects` | Projectoverzicht |
| `/projects/new` | Nieuw project |
| `/projects/:id` | Projectdetails |
| `/projects/:id/edit` | Project bewerken |
| `/blogposts` | Blogpostoverzicht |
| `/blogposts/new` | Nieuwe blogpost |
| `/blogposts/:id` | Blogpostdetails |
| `/blogposts/:id/edit` | Blogpost bewerken |
| `/login` | Inloggen |
| `/register` | Registreren |
| `*` | Niet-bestaande pagina |

De frontend haalt gegevens op via de eigen ASP.NET Core API.

De API-functies zijn gescheiden van de React-componenten. Hierdoor blijft de communicatie met de backend overzichtelijk.

### Vite proxy

Tijdens de lokale ontwikkeling stuurt Vite requests die beginnen met `/api` door naar:

```text
http://localhost:5278
```

Hierdoor kunnen frontend en backend lokaal samenwerken zonder dat de frontend rechtstreeks een andere API-host hoeft te gebruiken.

## 9. Applicatie lokaal starten

### Benodigdheden

- .NET 10 SDK
- Node.js en npm
- SQL Server Express
- Visual Studio Code of een andere code-editor

### Stap 1 – Database starten

Start SQL Server Express en controleer of de instantie `SQLEXPRESS` beschikbaar is.

Open een terminal in de hoofdmap van het project, waar `WPFW3.csproj` staat.

Voer uit:

```powershell
dotnet restore
dotnet ef database update
```

### Stap 2 – Backend starten

Start de API met het HTTP-profiel:

```powershell
dotnet run --launch-profile http
```

De API is beschikbaar op:

```text
http://localhost:5278
```

Swagger UI is beschikbaar op:

```text
http://localhost:5278/swagger
```

### Stap 3 – Frontend starten

Open een tweede terminal.

Ga naar de frontendmap:

```powershell
cd frontend
```

Installeer de benodigde packages:

```powershell
npm install
```

Start de Vite-ontwikkelserver:

```powershell
npm run dev
```

De React-applicatie is beschikbaar op:

```text
http://localhost:5173
```

De frontend communiceert via de Vite proxy met de backend.

### Applicatie stoppen

Om de backend of frontend te stoppen:

1. Klik in de betreffende terminal.
2. Druk op `Ctrl + C`.

## 10. Tests uitvoeren

De integratietests staan in het project `WPFW3.Tests`.

De tests gebruiken een SQLite in-memory database. Hierdoor kunnen de tests worden uitgevoerd zonder de ontwikkeldatabase te wijzigen.

Voer vanuit de hoofdmap uit:

```powershell
dotnet test
```

Voor testresultaten met code coverage:

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

Voor een coverage-rapport kan ReportGenerator worden gebruikt:

```powershell
dotnet tool install --global dotnet-reportgenerator-globaltool
```

Als ReportGenerator al geïnstalleerd is:

```powershell
dotnet tool update --global dotnet-reportgenerator-globaltool
```

Voorbeeld om een HTML-rapport te maken:

```powershell
reportgenerator "-reports:WPFW3.Tests/TestResults/**/coverage.cobertura.xml" "-targetdir:coveragereport" "-reporttypes:Html"
```

Het rapport wordt aangemaakt in de map `coveragereport`.

## 11. Beveiliging en productie

De huidige configuratie is bedoeld voor lokale ontwikkeling.

Voor online publicatie moet rekening worden gehouden met:

- Authenticatiecookies moeten in productie Secure gebruiken.
- Bij gebruik van verschillende domeinen moeten CORS en cookie-instellingen correct worden geconfigureerd.
- Voor muterende requests moet CSRF-bescherming worden toegevoegd en getest.
- Data Protection-sleutels moeten duurzaam worden opgeslagen, zodat authenticatiecookies geldig kunnen blijven na herstarts.
- De lokale Vite proxy is alleen bedoeld voor ontwikkeling. In productie moet de webserver of hostingomgeving de `/api`-requests naar de backend doorsturen.
- Gevoelige configuratie en wachtwoorden mogen niet in de GitHub-repository worden opgeslagen.

## 12. Git en repository

De broncode wordt beheerd met Git en staat op GitHub:

https://github.com/Nuseema/WPFW3

Buildbestanden, testresultaten, lokale configuratie en gevoelige bestanden worden niet in de repository opgenomen.

## 13. Conclusie

Met dit project heb ik een portfoliosite ontwikkeld met een gescheiden frontend en backend.

De backend gebruikt ASP.NET Core Web API, Entity Framework Core en SQL Server. De frontend gebruikt React, Vite en React Router.

Daarnaast bevat de applicatie gebruikersregistratie, cookie-authenticatie, rollen, autorisatie, CRUD-functionaliteit, invoervalidatie en integratietests.

De applicatie is lokaal te starten en de API en frontend werken samen via de Vite proxy.