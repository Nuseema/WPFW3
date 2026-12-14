## Docker – lokaal uitvoeren

### Benodigdheden
- Docker Desktop
- Docker Compose

### Omgevingsvariabelen instellen

Maak in de hoofdmap een bestand `.env` op basis van `.env.example`.

Vul de benodigde wachtwoorden en e-mailadressen in. Gebruik sterke wachtwoorden en deel het `.env`-bestand nooit via Git.

### Database starten en migraties uitvoeren

Start eerst de SQL Server-container:

```powershell
docker compose up -d db
```

Wacht totdat de database de status `healthy` heeft:

```powershell
docker compose ps
```

Voer daarna de Entity Framework-migraties uit:

```powershell
dotnet ef database update --connection "Server=localhost,14330;Database=PortfolioDb;User Id=sa;Password=JOUW_SA_WACHTWOORD;TrustServerCertificate=True"
```

Vervang `JOUW_SA_WACHTWOORD` door het wachtwoord uit je lokale `.env`-bestand.

### Applicatie starten

Bouw de API en frontend en start alle containers:

```powershell
docker compose up -d --build
```

Open de applicatie in je browser:

http://localhost:3000

De applicatie bestaat uit drie Docker-services:
- **Frontend:** React-productiebuild aangeboden via Nginx.
- **API:** ASP.NET Core Web API.
- **Database:** SQL Server 2022.

### Containers stoppen en databasegegevens behouden

Gebruik:

```powershell
docker compose down
```

De databasegegevens blijven behouden in het Docker-volume `sqldata`.

Start de applicatie opnieuw met:

```powershell
docker compose up -d
```

**Let op:** Gebruik `docker compose down -v` niet wanneer je de databasegegevens wilt behouden. Hiermee verwijder je ook het databasevolume.

### Databasevolume controleren

```powershell
docker volume ls
```

Het volume heet standaard `wpfw3_sqldata`.
