using NutriSubs.Data.Entities;

namespace NutriSubs.Data.Repositories
{
    public interface ISavedShoppingListRepository
    {
        Task<int> SaveAsync(string name, Models.ShoppingList shoppingList);
        Task<List<SavedShoppingListEntity>> GetAllAsync();
        Task<SavedShoppingListEntity?> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
