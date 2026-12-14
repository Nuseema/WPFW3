# WPFW3 – Portfolio

## 1. Projectbeschrijving

Dit project is een portfolioapplicatie met een React-frontend, een ASP.NET Core Web API en een SQL Server-database.

De applicatie bevat twee soorten inhoud:
- Projecten
- Blogposts

Gebruikers kunnen zich registreren en inloggen. De applicatie gebruikt ASP.NET Core Identity voor authenticatie en autorisatie.

## 2. Gebruikte technologieën

- C# en ASP.NET Core 10
- Entity Framework Core
- ASP.NET Core Identity
- SQL Server
- React
- Vite
- Docker en Docker Compose
- Nginx
- Azure Container Registry
- Azure Container Apps
- Azure SQL Database
- GitHub Actions

## 3. Lokaal starten zonder Docker

### Benodigdheden

Installeer:
- .NET SDK 10
- Node.js
- SQL Server Express
- Visual Studio Code of een andere code-editor

### Database configureren

Start SQL Server Express en controleer of de databaseverbinding werkt.

De lokale connection string wordt ingesteld met User Secrets. Zo staat het databasewachtwoord niet in de repository.

Voer in de hoofdmap van het project uit:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Pas de connection string aan als je een andere SQL Server-instantie gebruikt.

### Database-migraties toepassen

Voer in de hoofdmap uit:

```powershell
dotnet ef database update
```

Hiermee worden de bestaande Entity Framework Core-migraties op de database toegepast.

### Testrollen beschikbaar maken

In de ontwikkelomgeving worden de rollen Gast, Editor en Admin aangemaakt.

De Editor- en Admin-testaccounts worden ingesteld via User Secrets.

Voorbeeld:

```powershell
dotnet user-secrets set "Seed:EditorEmail" "editor@example.com"
dotnet user-secrets set "Seed:EditorPassword" "VUL_EEN_EIGEN_WACHTWOORD_IN"
dotnet user-secrets set "Seed:AdminEmail" "admin@example.com"
dotnet user-secrets set "Seed:AdminPassword" "VUL_EEN_EIGEN_WACHTWOORD_IN"
```

Gebruik eigen wachtwoorden en deel deze niet in GitHub.

### Backend starten

Open een terminal in de hoofdmap van het project:

```powershell
dotnet restore
dotnet run
```

De API gebruikt lokaal het HTTP-adres:

`http://localhost:5278`

De Swagger-documentatie is beschikbaar via:

`http://localhost:5278/swagger`

### Frontend starten

Open een tweede terminal:

```powershell
cd frontend
npm install
npm run dev
```

De React-frontend is bereikbaar via:

`http://localhost:5173`

Vite stuurt API-verzoeken via de proxy door naar de lokale API.

## 4. Docker Compose

De applicatie kan ook volledig met Docker Compose worden gestart.

### Configuratie invullen

Maak in de hoofdmap een `.env`-bestand op basis van `.env.example`.

Vul daarin eigen waarden in voor:
- MSSQL_SA_PASSWORD
- SEED_EDITOR_EMAIL
- SEED_EDITOR_PASSWORD
- SEED_ADMIN_EMAIL
- SEED_ADMIN_PASSWORD

Het echte `.env`-bestand wordt niet naar GitHub gepusht. Het staat in `.gitignore`.

### Database starten

Start eerst alleen de database:

```powershell
docker compose up -d db
```

Controleer of de database gezond is:

```powershell
docker compose ps
```

Pas daarna de migraties toe:

```powershell
dotnet ef database update --connection "Server=localhost,14330;Database=PortfolioDb;User Id=sa;Password=VUL_HIER_JE_EIGEN_WACHTWOORD_IN;TrustServerCertificate=True"
```

Gebruik het wachtwoord uit je lokale `.env`-bestand.

### Alle services starten

Start vervolgens de volledige applicatie:

```powershell
docker compose up -d --build
```

De services zijn:
- db: SQL Server
- api: ASP.NET Core API
- frontend: React met Nginx

De applicatie is bereikbaar via:

`http://localhost:3000`

De API is bereikbaar via:

`http://localhost:8080`

### Status controleren

```powershell
docker compose ps
```

### Logs bekijken

```powershell
docker compose logs
```

### Applicatie stoppen

```powershell
docker compose down
```

### Databasegegevens behouden

De SQL Server-database gebruikt het Docker-volume `sqldata`.

Wanneer containers worden verwijderd en opnieuw aangemaakt, blijven de databasegegevens behouden zolang het volume niet wordt verwijderd.

Gebruik daarom niet `docker compose down -v` wanneer je de databasegegevens wilt bewaren.

## 5. Tests uitvoeren

De backendtests staan in het project `WPFW3.Tests`.

De tests gebruiken een SQLite in-memory database via een testfactory. Hierdoor worden de tests onafhankelijk van de lokale SQL Server uitgevoerd.

Voer vanuit de hoofdmap uit:

```powershell
dotnet test WPFW3.slnx
```

Voor een Release-test:

```powershell
dotnet test WPFW3.slnx --configuration Release
```

De tests controleren onder andere:
- Projecten en blogposts ophalen.
- Projecten en blogposts aanmaken, wijzigen en verwijderen.
- Registratie en login.
- Toegang zonder authenticatie.
- Autorisatie met Gast, Editor en Admin.
- Beveiligde schrijfverzoeken.

Het project bevat 45 backendtests. Bij de laatste controle zijn alle 45 tests geslaagd.

### Frontend bouwen

Voer in de map `frontend` uit:

```powershell
npm ci
npm run build
```

Hiermee wordt gecontroleerd of de React-frontend succesvol gebouwd kan worden.

## 6. Beveiliging

De applicatie gebruikt ASP.NET Core Identity voor gebruikersbeheer.

De rollen zijn:
- Gast: mag gegevens bekijken.
- Editor: mag projecten en blogposts beheren.
- Admin: mag projecten en blogposts beheren.

De API controleert de rollen voordat schrijfverzoeken worden uitgevoerd.

De applicatie gebruikt daarnaast:
- HttpOnly-authenticatiecookies.
- HTTPS in de productieomgeving.
- CSRF-bescherming met antiforgery-tokens.
- Forwarded Headers voor de Azure-proxyomgeving.
- Secrets en User Secrets voor gevoelige configuratie.

Wachtwoorden, tokens, cookies en sleutels worden niet in de repository opgeslagen.

## 7. Publicatie naar Microsoft Azure

De applicatie is gepubliceerd naar Microsoft Azure.

Gebruikte Azure-onderdelen:

- Azure Container Registry: opslag van Docker-images.
- Azure Container Apps: uitvoeren van de frontend en API.
- Azure SQL Database: opslag van projecten, blogposts en gebruikersgegevens.
- Azure Resource Group: beheer van de gebruikte Azure-resources.

### Online applicatie

Frontend:

https://portfolio-web.thankfulcliff-3f46ae55.francecentral.azurecontainerapps.io/

API:

https://portfolio-api.thankfulcliff-3f46ae55.francecentral.azurecontainerapps.io/

De frontend gebruikt Nginx om API-verzoeken door te sturen naar de ASP.NET Core API.

De API gebruikt Azure SQL Database voor het ophalen en opslaan van gegevens.

Databasegegevens blijven hierdoor behouden wanneer een nieuwe versie van de applicatie wordt gepubliceerd.

## 8. Automatisch publiceren met GitHub Actions

De workflow staat in:

`.github/workflows/deploy.yml`

De workflow wordt gestart wanneer er een push naar de `main`-branch plaatsvindt.

De workflow bestaat uit drie jobs:

1. Backend tests: voert de xUnit-tests uit.
2. Frontend build: installeert npm-pakketten en bouwt de React-frontend.
3. Deploy to Azure: bouwt en publiceert de Docker-images naar Azure Container Registry en werkt de Azure Container Apps bij.

De deploy-job wacht totdat de backendtests en frontend-build succesvol zijn afgerond.

Voor de Azure-authenticatie wordt OpenID Connect met een User Assigned Managed Identity gebruikt.

De GitHub Actions-workflow kan worden bekeken via:

https://github.com/Nuseema/WPFW3/actions

### Publicaties

Eerste succesvolle publicatie:

https://github.com/Nuseema/WPFW3/actions/runs/49251460809

Bijbehorende commit:

https://github.com/Nuseema/WPFW3/commit/99a7d63048531728ee33fec8339eda93cbf66f5d

Tweede succesvolle publicatie:

https://github.com/Nuseema/WPFW3/actions/runs/49256715430

Bijbehorende commit:

https://github.com/Nuseema/WPFW3/commit/5617150a7034b1264379016b248f015027e3a85c

Bij de tweede publicatie is de footer aangepast naar `Portfolio, versie 2`.

## 9. Repositorystructuur

```text
WPFW3/
├── Controllers/
├── Data/
├── DTOs/
├── Models/
├── Services/
├── Migrations/
├── WPFW3.Tests/
├── frontend/
│   ├── src/
│   ├── Dockerfile
│   ├── nginx.conf.template
│   └── package.json
├── .github/
│   └── workflows/
│       └── deploy.yml
├── .dockerignore
├── .env.example
├── .gitignore
├── Dockerfile
├── docker-compose.yml
├── WPFW3.csproj
└── README.md
```

## 10. Repository

GitHub:

https://github.com/Nuseema/WPFW3
