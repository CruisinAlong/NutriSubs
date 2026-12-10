using NutriSubs.Models;

namespace NutriSubs.Services
{
    // Lightweight in-memory store of each recipe's current adjusted shopping list (after
    // serving/substitution changes), keyed by recipe name. This is what makes "combine
    // shopping lists from multiple recipes" possible without persisting full adjusted
    // recipe state to the database. Session-scoped only (cleared when the app restarts) -
    // no new dependency or storage mechanism is introduced for this.
    public static class RecipeSessionStore
    {
        private static readonly Dictionary<string, ShoppingList> LatestShoppingLists = new();

        // Called by RecipePage whenever servings or substitutions change, so the stored
        // list is always the most recent adjusted state and never goes stale.
        public static void UpdateShoppingList(string recipeName, ShoppingList shoppingList)
        {
            LatestShoppingLists[recipeName] = shoppingList;
        }

        public static IReadOnlyCollection<string> GetRecipeNamesWithShoppingLists() => LatestShoppingLists.Keys.ToList();

        public static List<ShoppingList> GetShoppingLists(IEnumerable<string> recipeNames) =>
            recipeNames
                .Where(LatestShoppingLists.ContainsKey)
                .Select(name => LatestShoppingLists[name])
                .ToList();
    }
}
