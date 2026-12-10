using NutriSubs.Data.Entities;
using NutriSubs.Data.Repositories;
using NutriSubs.Data.Seed;
using SQLite;

namespace NutriSubs.Data
{
    // Owns schema creation, versioning, and (idempotent) seeding. Called once during
    // app startup via dependency injection, not from Views or on every navigation.
    public class DatabaseInitializer
    {
        private readonly SubstitutionDatabase _database;
        private readonly DatabaseSeeder _seeder;

        private Task? _initializationTask;
        private readonly object _lock = new();

        public DatabaseInitializer(SubstitutionDatabase database, DatabaseSeeder seeder)
        {
            _database = database;
            _seeder = seeder;
        }

        // Safe to call multiple times (e.g. from multiple pages); the underlying work
        // only runs once per app session.
        public Task InitializeAsync()
        {
            lock (_lock)
            {
                _initializationTask ??= InitializeInternalAsync();
                return _initializationTask;
            }
        }

        private async Task InitializeInternalAsync()
        {
            try
            {
                await CreateSchemaAsync();
                var needsSeedReset = await MigrateAsync();

                if (needsSeedReset)
                    await _seeder.ResetAsync();

                await _seeder.SeedAsync();
            }
            catch (Exception ex)
            {
                // Database issues shouldn't crash the app; the substitution feature degrades
                // gracefully (lookup returns empty results) and the rest of the app keeps working.
                System.Diagnostics.Debug.WriteLine($"[NutriSubs] Substitution database initialization failed: {ex}");
                throw new SubstitutionDatabaseException(
                    "The substitution database could not be initialized.", ex);
            }
        }

        private async Task CreateSchemaAsync()
        {
            var connection = _database.Connection;

            await connection.CreateTableAsync<SchemaInfoEntity>();
            await connection.CreateTableAsync<IngredientEntity>();
            await connection.CreateTableAsync<IngredientAliasEntity>();
            await connection.CreateTableAsync<SourceEntity>();
            await connection.CreateTableAsync<SubstitutionEntity>();
            await connection.CreateTableAsync<SubstitutionComponentEntity>();
            await connection.CreateTableAsync<SubstitutionUseCaseEntity>();
            await connection.CreateTableAsync<SavedShoppingListEntity>();
        }

        // Returns true if the seed-managed tables (Ingredients, Substitutions, etc.) should
        // be wiped before reseeding - used when the curated dataset itself was replaced
        // (schema version 3: redone with verified university-extension substitutions),
        // rather than just incrementally extended.
        private async Task<bool> MigrateAsync()
        {
            var connection = _database.Connection;

            var info = await connection.Table<SchemaInfoEntity>().FirstOrDefaultAsync();

            if (info is null)
            {
                // Fresh database: record the current version directly, no migration needed.
                await connection.InsertAsync(new SchemaInfoEntity { Id = 1, Version = SchemaVersion.Current });
                return false;
            }

            if (info.Version == SchemaVersion.Current)
                return false;

            var needsSeedReset = info.Version < 3;

            info.Version = SchemaVersion.Current;
            info.UpdatedAt = DateTime.UtcNow;
            await connection.UpdateAsync(info);

            return needsSeedReset;
        }
    }
}
