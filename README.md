# Demo - Orderverwerking (MAUI client + Web API)

## Doel van dit project
Dit repository bevat een demo-implementatie van een eenvoudige orderverwerkingsoplossing:
- Een .NET MAUI client waar een verkoper (admin) orders kan aanmaken voor klanten.
- Een ASP.NET Core Web API backend die orders valideert, persistenteert, publiceert naar een queue (RabbitMQ) en een ORDERS05-achtige iDoc naar SAP simuleert.

De opzet is bedoeld als referentie/demo voor integratiepatronen (API, queue, DLQ/fallback, iDoc) en bevat veilige verbeteringen voor ontwikkeling (versleutelde fallback DB, JWT-demo auth).

---

## Overzicht van projecten en mappen
Top-level mapstructuur (belangrijkste items):

```
/ (repo root)
├─ Demo/                # (optioneel) extra project
├─ Demo.Models/         # Gedeelde modelklassen tussen client en server
├─ Demo.Web/            # ASP.NET Core Web API (backend)
│  ├─ Controllers/      # API controllers (orders, boeken, klanten, fallback, health, auth)
│  ├─ Data/             # EF Core DbContext en Migrations
│  ├─ Services/         # Business/logical services (RabbitMQ, SAP iDoc, fallback, validation)
│  └─ appsettings.json
├─ Demo.Maui/           # .NET MAUI client app (verkoper UI)
│  ├─ Views/
│  ├─ ViewModels/
│  └─ Services/         # ApiService voor HTTP-calls
└─ README.md
```

---

## Technologieën
- .NET 9
- ASP.NET Core Web API
- .NET MAUI voor de client
- Entity Framework Core (SQLite) voor domain database
- Microsoft.Data.Sqlite
- RabbitMQ (via `RabbitMQ.Client`) — producer in demo
- AES-encryptie voor fallback SQLite DLQ
- JWT Bearer (demo token issuer) voor admin endpoints
- Polly voor retry policies

---

## Projecten en belangrijke bestanden (uitleg per project)

### `Demo.Models`
Bevat gedeelde POCO-modelklassen die door zowel backend als client worden gebruikt.
Belangrijke bestanden:
- `Boek.cs` — model voor boeken. Velden: `Id`, `Titel`, `Prijs`.
- `Klant.cs` — model voor klantgegevens.
- `Order.cs` — model voor een order (FKs naar `KlantId`, `BoekId`, `Aantal`, `TotaalPrijs`, `AangemaaktOp`).
- `OrderCreateDto.cs` — DTO met `KlantId`, `BoekId`, `Aantal` gebruikt bij orderplaatsing vanuit client.
- `OrderResponse.cs` — antwoordstructuur met Salesforce id, SAP status en bericht.

### `Demo.Web` (backend)
Dit is de API en applicatielogica.
Belangrijkste onderdelen en hun doel:

- `Program.cs` — configureert services, authenticatie (JWT), DI en voert EF migrations bij startup met `Database.Migrate()`.

- `Data/AppDbContext.cs` — EF Core `DbContext` met `DbSet<Boek>`, `DbSet<Klant>`, `DbSet<Order>`. Ook `OnModelCreating` met seeddata (boeken + demo klant).
- `Data/Migrations/20260108000000_AanmaakInitialeDatabase.cs` — handgemaakte EF-migratie ( genaamd `AanmaakInitialeDatabase`) die de tabellen en seeddata aanmaakt.

- `Controllers/OrdersController.cs` — API endpoint `POST /api/orders`:
  - Valideert `OrderCreateDto`.
  - Laadt `Klant` en `Boek` uit database (verkoper gebruikt bestaande records; geen directe mutation van klant/boek door order flow).
  - Maakt en persistert `Order` (server genereert `Id = Guid.NewGuid()`), berekent `TotaalPrijs`.
  - Roept `OrderOrchestrator` aan om te publiceren naar RabbitMQ en SAP iDoc.

- `Controllers/BooksController.cs` — CRUD endpoints voor boeken (`/api/boeken`). Server genereert Id bij create.
- `Controllers/CustomersController.cs` — CRUD endpoints voor klanten (`/api/klanten`). Server genereert Id bij create.
- `Controllers/FallbackController.cs` — admin endpoints (`/api/fallback`) om fallback items/idocs/status te inspecteren. Beschermd met JWT "AdminPolicy".
- `Controllers/HealthController.cs` — `/health` endpoint dat RabbitMQ status en fallback backlog rapporteert.
- `Controllers/AuthController.cs` — demo endpoint `/api/auth/token` dat een JWT uitgeeft (gebruik enkel voor dev/test).

- `Services/RabbitMqProducer.cs` — publiceert berichten naar RabbitMQ. Gebruikt Polly retry en valt terug naar fallback (durable SQLite).
- `Services/RabbitMqConnectionHolder.cs` — houdt RabbitMQ verbinding (dynamisch geladen in deze demo).
- `Services/SapIdocService.cs` — transformeert `Order` naar ORDERS05-achtige iDoc XML, schrijft iDoc naar fallback en simuleert SAP verwerking (status updates).
- `Services/SqliteFallbackQueueService.cs` — durable fallback met SQLite en AES-encryptie. Vereist env var `FALLBACK_ENCRYPTION_KEY` (base64 32 bytes).
- `Services/ValidationService.cs` — eenvoudige domeinvalidatie van orders.
- `Services/ApiKeyService.cs` — demo API-key validatie (waarde `demo-key`).

Belangrijke config:
- `appsettings.json` — configureer RabbitMQ settings en connection strings.
- Env vars:
  - `FALLBACK_ENCRYPTION_KEY` — base64 32-bytes AES key voor encryptie van fallback payloads.
  - `JWT_SIGNING_KEY` of `Jwt:Key` in config — signing key voor demo JWT tokens.

Security notes:
- Admin endpoints beschermen we met JWT (policy `AdminPolicy` vereist role `admin`).
- `X-API-KEY` wordt nog gebruikt door de MAUI client to keep demo simple for the orders endpoint.
- In productie: vervang demo API-key en demo token issuer door echte IdP en sla secrets in Key Vault.

### `Demo.Maui` (client)
MAUI-app voor de verkoper (admin) om orders te maken.
Belangrijke bestanden:
- `Services/ApiService.cs` — wrapper voor HTTP-calls naar backend (`/api/boeken`, `/api/klanten`, `/api/orders`, `/api/klanten POST` en `/api/boeken POST`).
- `ViewModels/OrderViewModel.cs` — laadt boeken en klanten, houdt geselecteerde boek/klant bij, valideert invoer en stuurt `OrderCreateDto` naar backend.
- `Views/OrderPage.xaml` — UI met pickers voor boek en klant, toont prijs (EUR) en klantgegevens, knop om order te plaatsen.

Client gedrag:
- Verkoper selecteert een bestaande klant en boek of kan nieuwe aanmaken. Bij nieuwe creatie maakt de server nu altijd zelf een id (`server`-policy).
- De client stuurt `OrderCreateDto` (KlantId, BoekId, Aantal) naar backend. Backend maakt order-id.

---

## Hoe lokaal te draaien (kort)
Benodigdheden:
- .NET 9 SDK
- (optioneel) RabbitMQ tijdens integratietests — de app werkt ook met fallback als RabbitMQ niet beschikbaar is.

1. Stel environment variables in (PowerShell voorbeeld):

```powershell
$env:JWT_SIGNING_KEY = "<een-veilige-random-string>"
# Genereer 32 bytes base64 key:
$bytes = New-Object byte[] 32; (New-Object System.Random).NextBytes($bytes); [Convert]::ToBase64String($bytes) | Set-Clipboard
$env:FALLBACK_ENCRYPTION_KEY = "<plak-de-base64-key-hier>"
```

2. Start backend:

```powershell
cd Demo.Web
dotnet run
```

- `Program.cs` roept `Database.Migrate()` bij startup; de SQLite domain database (`appdomain.db`) en de fallback DB worden aangemaakt en seeded. De handmatige migratie `Data/Migrations/20260108000000_AanmaakInitialeDatabase.cs` is opgenomen.

3. Start MAUI app (in Visual Studio of via `dotnet build` / `dotnet run` per target).

---

## Database / migraties
- De project bevat een handgemaakte migratie in `Demo.Web/Data/Migrations/20260108000000_AanmaakInitialeDatabase.cs` met Nederlandse naam `AanmaakInitialeDatabase`.
- Je kunt op ontwikkelmachine ook `dotnet ef migrations add` gebruiken, maar in deze demo is een compatibele migratie al toegevoegd.

EF tools (optioneel):
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project Demo.Web --startup-project Demo.Web -o Data/Migrations
dotnet ef database update --project Demo.Web --startup-project Demo.Web
```

Hoe het gegenereerde SQL-script toe te passen
-------------------------------------------

Het CI-proces genereert een idempotent SQL-script `Demo.Web/Data/Migrations/generated_migration.sql` en uploadt dit als artifact. Je kunt dit script ook lokaal uitvoeren.

- Voor SQLite (lokaal):

```bash
# Voer het script uit tegen de appdomain.db (maakt file aan indien nodig)
sqlite3 appdomain.db < Demo.Web/Data/Migrations/generated_migration.sql
```

- Voor andere databases (voorbeeld SQL Server):

```powershell
# Voor SQL Server gebruik sqlcmd of een deploy pipeline. Het script moet mogelijk aangepast worden voor SQL Server dialect.
sqlcmd -S <server> -d <database> -i Demo.Web/Data/Migrations/generated_migration.sql
```

Opmerkingen:
- Het script is idempotent (maakt gebruik van `CREATE TABLE IF NOT EXISTS` en `INSERT OR IGNORE`) zodat je het meerdere keren veilig kunt uitvoeren.
- Als je een andere database engine gebruikt (Postgres, SQL Server), genereer in de CI een engine-specifiek script of gebruik EF migrations rechtstreeks.


---

## API overzicht (kort)
- `POST /api/orders` — plaats order (`OrderCreateDto`)
- `GET /api/boeken` — lijst boeken
- `GET /api/boeken/{id}` — boek details
- `POST /api/boeken` — maak boek (server genereert id)
- `GET /api/klanten` — lijst klanten
- `POST /api/klanten` — maak klant (server genereert id)
- `GET /api/fallback/*` — admin inspectie van fallback (beveiligd met JWT AdminPolicy)
- `GET /health` — health endpoint
- `POST /api/auth/token` — demo JWT issuer (gebruik alleen dev/test)

---

## Technische implementatie (kort)
- Orders worden persistente opgeslagen met EF Core. Daarna wordt de verwerking asynchroon gestart:
  - `RabbitMqProducer` publiceert naar queue `salesforce_orders`. Als publish faalt wordt het bericht opgeslagen in de encrypted fallback SQLite DB.
  - `SapIdocService` bouwt een ORDERS05-achtige XML iDoc en schrijft die naar de fallback; een background task simuleert SAP-verwerking en updatet een status.
- `SqliteFallbackQueueService` versleutelt payloads met AES (key uit `FALLBACK_ENCRYPTION_KEY`) en slaat ze op in `fallback.db`.
- Admin endpoints en health endpoints geven inzicht in backlog en systeemstatus.

---

## Notities voor teamleden
- Alle comments  code  met korte uitleg per bestand.
- Voor productie: verwijder demo API-keys, gebruik een echte IdP (OAuth2/OpenID), bewaar secrets in Key Vault en zorg dat fallback DB niet op onveilige manier toegankelijk is.
- Voor support: gebruik `GET /health` en inspecteer fallback via `GET /api/fallback/*` met admin token.

---
