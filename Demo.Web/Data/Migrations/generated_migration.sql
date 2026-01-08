-- Idempotent SQL migratie script voor SQLite
-- Naam migratie: AanmaakInitialeDatabase
-- Genereerd handmatig omdat dotnet-ef niet kon runnen in deze omgeving.

PRAGMA foreign_keys = ON;

-- Maak tabel Boeken aan
CREATE TABLE IF NOT EXISTS Boeken (
  Id TEXT PRIMARY KEY,
  Titel TEXT NOT NULL,
  Prijs NUMERIC NOT NULL
);

-- Maak tabel Klanten aan
CREATE TABLE IF NOT EXISTS Klanten (
  Id TEXT PRIMARY KEY,
  Naam TEXT NOT NULL,
  Email TEXT NOT NULL,
  Adres TEXT
);

-- Maak tabel Orders aan
CREATE TABLE IF NOT EXISTS Orders (
  Id TEXT PRIMARY KEY,
  KlantId TEXT NOT NULL,
  BoekId TEXT NOT NULL,
  Aantal INTEGER NOT NULL,
  TotaalPrijs NUMERIC NOT NULL,
  AangemaaktOp TEXT NOT NULL,
  FOREIGN KEY (BoekId) REFERENCES Boeken(Id) ON DELETE CASCADE,
  FOREIGN KEY (KlantId) REFERENCES Klanten(Id) ON DELETE CASCADE
);

-- Indexen
CREATE INDEX IF NOT EXISTS IX_Orders_BoekId ON Orders(BoekId);
CREATE INDEX IF NOT EXISTS IX_Orders_KlantId ON Orders(KlantId);

-- Seed data boeken (gebruik INSERT OR IGNORE om idempotent te zijn)
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('11111111-1111-1111-1111-111111111111', 'C# in Depth', 49.99);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('22222222-2222-2222-2222-222222222222', 'ASP.NET Core Unleashed', 59.50);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('33333333-3333-3333-3333-333333333333', 'Entity Framework Core Cookbook', 39.00);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('44444444-4444-4444-4444-444444444444', 'Pro LINQ', 34.95);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('55555555-5555-5555-5555-555555555555', 'Design Patterns in C#', 45.00);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('66666666-6666-6666-6666-666666666666', 'Clean Code C# Edition', 42.50);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('77777777-7777-7777-7777-777777777777', 'Concurrency in .NET', 54.00);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('88888888-8888-8888-8888-888888888888', 'Microservices with .NET', 61.25);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('99999999-9999-9999-9999-999999999999', 'Practical Azure', 57.75);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee', 'Refactoring .NET', 48.00);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('bbbbbbbb-cccc-dddd-eeee-ffffffffffff', 'Docker for .NET Developers', 36.50);
INSERT OR IGNORE INTO Boeken (Id, Titel, Prijs) VALUES ('cccccccc-dddd-eeee-ffff-000000000000', 'Advanced ASP.NET Core', 64.00);

-- Seed demo klant
INSERT OR IGNORE INTO Klanten (Id, Naam, Email, Adres) VALUES ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'Demo Klant', 'demo@example.com', 'Demo Straat 1');

-- Klaar

-- Toepassen op lokale SQLite DB:
-- sqlite3 appdomain.db < Demo.Web/Data/Migrations/generated_migration.sql

-- Opmerking:
-- Dit script is handmatig samengesteld op basis van de C# migratie en is idempotent (kan meerdere keren veilig worden uitgevoerd).
