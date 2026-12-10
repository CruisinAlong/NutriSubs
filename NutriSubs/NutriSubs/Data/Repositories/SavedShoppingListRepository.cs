using System.Text.Json;
using NutriSubs.Data.Entities;
using NutriSubs.Models;

namespace NutriSubs.Data.Repositories
{
    // Persists shopping lists so they can be accessed later (e.g. from the Home screen)
    // across app restarts. Entries/source recipe names are stored as JSON blobs since the
    // list is always saved/loaded as a whole, not queried by individual entry.
    public class SavedShoppingListRepository : ISavedShoppingListRepository
    {
        private readonly SubstitutionDatabase _database;

        public SavedShoppingListRepository(SubstitutionDatabase database)
        {
            _database = database;
        }

        public async Task<int> SaveAsync(string name, ShoppingList shoppingList)
        {
            var entity = new SavedShoppingListEntity
            {
                Name = name,
                SourceRecipeNamesJson = JsonSerializer.Serialize(shoppingList.SourceRecipeNames),
                EntriesJson = JsonSerializer.Serialize(shoppingList.Entries),
                CreatedAt = DateTime.UtcNow
            };

            await _database.Connection.InsertAsync(entity);
            return entity.Id;
        }

        public Task<List<SavedShoppingListEntity>> GetAllAsync()
        {
            return _database.Connection.Table<SavedShoppingListEntity>()
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public Task<SavedShoppingListEntity?> GetByIdAsync(int id)
        {
            return _database.Connection.Table<SavedShoppingListEntity>()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public Task DeleteAsync(int id)
        {
            return _database.Connection.DeleteAsync<SavedShoppingListEntity>(id);
        }
    }
}
