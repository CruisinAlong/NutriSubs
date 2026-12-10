using SQLite;

namespace NutriSubs.Data.Entities
{
    // A user-saved shopping list, persisted so it can be accessed later (e.g. from the
    // Home screen) across app restarts. Entries are stored as JSON since a shopping list
    // is always viewed/saved as a whole unit, not queried per-entry.
    [Table("SavedShoppingLists")]
    public class SavedShoppingListEntity
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; } = string.Empty;

        // JSON-serialized List<string> of source recipe names.
        [NotNull]
        public string SourceRecipeNamesJson { get; set; } = string.Empty;

        // JSON-serialized List<ShoppingListEntry>.
        [NotNull]
        public string EntriesJson { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
