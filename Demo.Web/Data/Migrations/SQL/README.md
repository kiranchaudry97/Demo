Deze map bevat automatisch gegenereerde SQL scripts voor database-migraties.

Bestand `generated_migration.sql` wordt door de CI workflow aangemaakt via `dotnet ef migrations script --idempotent`.

Gebruik:
- Lokale preview: `dotnet ef migrations script --project Demo.Web --startup-project Demo.Web --idempotent -o Demo.Web/Data/Migrations/SQL/generated_migration.sql`
- In CI: het script wordt gegenereerd en als artifact geüpload.

Opmerking: de repository bevat ook C# migratiebestanden (Code-first). Het SQL script is een handige artifact voor DB-as-code of deployments.
