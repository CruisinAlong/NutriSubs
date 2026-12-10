using NutriSubs.Models;
using NutriSubs.Data.Repositories;
using NutriSubs.Models;
using NutriSubs.Services;

namespace NutriSubs
{
    public partial class ShoppingListPage : ContentPage
    {
        private readonly ISavedShoppingListRepository? _savedShoppingListRepository;
        private ShoppingList? _combined;

        // Accepts one or more already-generated shopping lists (one per recipe) and
        // combines them for display. Passing a single-item list is the normal "view this
        // recipe's shopping list" case; passing multiple is the "combine lists" case.
        public ShoppingListPage(List<ShoppingList> shoppingLists)
        {
            InitializeComponent();

            _savedShoppingListRepository = Handler?.MauiContext?.Services.GetService<ISavedShoppingListRepository>();

            if (shoppingLists is null || shoppingLists.Count == 0)
            {
                SourceRecipesLabel.Text = "No recipes selected.";
                EmptyStateLabel.IsVisible = true;
                SaveButton.IsEnabled = false;
                return;
            }

            _combined = shoppingLists.Count == 1
                ? shoppingLists[0]
                : ShoppingListService.Combine(shoppingLists);

            SourceRecipesLabel.Text = _combined.SourceRecipeNames.Count == 1
                ? $"From: {_combined.SourceRecipeNames[0]}"
                : $"Combined from: {string.Join(", ", _combined.SourceRecipeNames)}";

            if (_combined.Entries.Count == 0)
            {
                EmptyStateLabel.IsVisible = true;
                SaveButton.IsEnabled = false;
                return;
            }

            EntriesCollectionView.ItemsSource = _combined.Entries
                .Select(ToDisplayItem)
                .OrderBy(e => e.IngredientName)
                .ToList();
        }

        // Reconstructs and displays a previously saved shopping list (e.g. opened from the
        // Home screen's "Saved Shopping Lists" entry point). The Save button is disabled
        // here since it's already saved.
        public ShoppingListPage(Data.Entities.SavedShoppingListEntity saved) : this(new List<ShoppingList>
        {
            new ShoppingList
            {
                SourceRecipeNames = System.Text.Json.JsonSerializer.Deserialize<List<string>>(saved.SourceRecipeNamesJson) ?? new List<string>(),
                Entries = System.Text.Json.JsonSerializer.Deserialize<List<ShoppingListEntry>>(saved.EntriesJson) ?? new List<ShoppingListEntry>(),
            }
        })
        {
            SaveButton.IsVisible = false;
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            if (_combined is null || _savedShoppingListRepository is null)
                return;

            SaveButton.IsEnabled = false;
            SaveButton.Text = "Saving...";

            try
            {
                var name = _combined.SourceRecipeNames.Count == 1
                    ? _combined.SourceRecipeNames[0]
                    : string.Join(" + ", _combined.SourceRecipeNames);

                await _savedShoppingListRepository.SaveAsync(name, _combined);
                await DisplayAlert("Shopping List", "Saved. You can access it from the Home screen.", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[NutriSubs] Failed to save shopping list: {ex}");
                await DisplayAlert("Shopping List", "Something went wrong while saving. Please try again.", "OK");
            }
            finally
            {
                SaveButton.IsEnabled = true;
                SaveButton.Text = "Save Shopping List";
            }
        }

        private static ShoppingListEntryDisplayItem ToDisplayItem(ShoppingListEntry entry)
        {
            var sourceText = entry.SourceRecipeNames.Count <= 1
                ? (entry.IsSubstitute ? "Substitute" : string.Empty)
                : $"Combined from: {string.Join(", ", entry.SourceRecipeNames)}";

            if (entry.IsSubstitute && entry.SourceRecipeNames.Count > 1)
                sourceText = $"Substitute \u2022 Combined from: {string.Join(", ", entry.SourceRecipeNames)}";

            return new ShoppingListEntryDisplayItem
            {
                IngredientName = entry.IngredientName,
                QuantityDisplay = string.IsNullOrWhiteSpace(entry.QuantityDisplay) ? "amount varies" : entry.QuantityDisplay,
                SourceDisplay = sourceText,
            };
        }

        private class ShoppingListEntryDisplayItem
        {
            public string IngredientName { get; set; } = string.Empty;
            public string QuantityDisplay { get; set; } = string.Empty;
            public string SourceDisplay { get; set; } = string.Empty;
        }
    }
}
