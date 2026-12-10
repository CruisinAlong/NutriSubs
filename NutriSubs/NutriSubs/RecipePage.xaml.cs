using NutriSubs.Models;

using NutriSubs.Services;

namespace NutriSubs
{
    public partial class RecipePage : ContentPage
    {
        private readonly Recipe _recipe;
        private readonly List<IngredientRowViewModel> _ingredientRows;
        private readonly int _baselineServings;
        private int _currentServings;

        // Event exposed for another team member to hook up the substitution feature later.
        // Example usage: recipePage.FindSubstitutesRequested += (s, recipe) => { /* navigate to substitution screen */ };
        public event EventHandler<Recipe>? FindSubstitutesRequested;

        // Opens a sample recipe by id (existing behavior, unchanged).
        public RecipePage(int recipeId)
            : this(SampleRecipes.GetById(recipeId)
                   ?? throw new ArgumentException($"No sample recipe found with id {recipeId}", nameof(recipeId)))
        {
        }

        // Opens a recipe object directly. Used for recipes imported from a URL,
        // which are displayed using the exact same screen/layout as sample recipes.
        public RecipePage(Recipe recipe)
        {
            InitializeComponent();

            _recipe = recipe ?? throw new ArgumentNullException(nameof(recipe));

            // The original (imported/sample) serving count is the fixed baseline every
            // quantity scaling calculation is performed from. It never changes for the
            // lifetime of this page, so repeated serving adjustments never compound.
            _baselineServings = _recipe.Servings > 0 ? _recipe.Servings : 1;
            _currentServings = _baselineServings;

            // Ingredient substitution and scaling state is tracked here, separately from
            // _recipe.Ingredients, so the original imported/sample recipe data is never
            // overwritten and undo/serving changes are always possible for this page's lifetime.
            _ingredientRows = _recipe.Ingredients
                .Select(text => new IngredientRowViewModel
                {
                    OriginalText = text,
                    ParsedOriginal = IngredientParsingService.Parse(text)
                })
                .ToList();

            NameLabel.Text = _recipe.Name;
            DescriptionLabel.Text = _recipe.Description;
            PrepTimeLabel.Text = $"Prep: {_recipe.PrepTimeMinutes} min";
            CookTimeLabel.Text = $"Cook: {_recipe.CookTimeMinutes} min";

            if (!string.IsNullOrWhiteSpace(_recipe.SourceUrl))
            {
                SourceUrlLabel.Text = $"Source: {_recipe.SourceUrl}";
                SourceUrlLabel.IsVisible = true;
            }

            InstructionsCollectionView.ItemsSource = _recipe.Instructions;

            RefreshIngredientsList();
            UpdateServingsLabel();
        }

        private void UpdateServingsLabel()
        {
            ServingsLabel.Text = _currentServings == _baselineServings
                ? $"{_currentServings} servings"
                : $"{_currentServings} servings (originally {_baselineServings})";
        }

        private void OnIncreaseServingsClicked(object? sender, EventArgs e)
        {
            _currentServings++;
            OnServingsChanged();
        }

        private void OnDecreaseServingsClicked(object? sender, EventArgs e)
        {
            // Prevent zero or negative serving counts; 1 is the lowest meaningful amount.
            if (_currentServings > 1)
                _currentServings--;

            OnServingsChanged();
        }

        private void OnServingsChanged()
        {
            UpdateServingsLabel();

            // Changing servings recalculates every row from its original parsed quantity
            // and the fixed baseline - it never multiplies an already-scaled value, and it
            // never clears a selected substitution.
            RefreshIngredientsList();
        }

        private async void OnIngredientSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            // CollectionView's SelectionMode="Single" keeps the item highlighted after
            // selection; clear it immediately so re-tapping the same ingredient still fires.
            IngredientsCollectionView.SelectedItem = null;

            if (e.CurrentSelection.FirstOrDefault() is not IngredientRowViewModel row)
                return;

            await OpenSubstitutesForRowAsync(row);
        }

        private async void OnFindSubstitutesClicked(object? sender, EventArgs e)
        {
            FindSubstitutesRequested?.Invoke(this, _recipe);

            if (_ingredientRows.Count == 0)
            {
                await DisplayAlert("Find Substitutes", "This recipe has no ingredients listed.", "OK");
                return;
            }

            var choice = await DisplayActionSheet(
                "Find substitutes for which ingredient?",
                "Cancel",
                null,
                _ingredientRows.Select(r => r.OriginalText).ToArray());

            if (string.IsNullOrWhiteSpace(choice) || choice == "Cancel")
                return;

            var row = _ingredientRows.FirstOrDefault(r => r.OriginalText == choice);
            if (row is null)
                return;

            await OpenSubstitutesForRowAsync(row);
        }

        private async Task OpenSubstitutesForRowAsync(IngredientRowViewModel row)
        {
            if (string.IsNullOrWhiteSpace(row.OriginalText))
            {
                await DisplayAlert("Find Substitutes", "This ingredient has no name to search for.", "OK");
                return;
            }

            // If the user has already applied a substitute to this ingredient, offer to
            // undo it instead of immediately re-opening the substitutes list, so changing
            // their mind back to the original ingredient is a single tap.
            if (row.IsSubstituted)
            {
                var action = await DisplayActionSheet(
                    $"\"{row.OriginalText}\" currently has a substitute applied.",
                    "Cancel",
                    null,
                    "Choose a different substitute",
                    "Undo substitution");

                if (string.IsNullOrWhiteSpace(action) || action == "Cancel")
                    return;

                if (action == "Undo substitution")
                {
                    row.AppliedSubstitute = null;
                    RefreshIngredientsList();
                    return;
                }
            }

            var lookupService = Handler?.MauiContext?.Services.GetService<ISubstitutionLookupService>();

            if (lookupService is null)
            {
                await DisplayAlert("Find Substitutes", "The substitution feature is unavailable right now.", "OK");
                return;
            }

            var substitutesPage = new SubstitutesPage(lookupService, row.OriginalText);
            substitutesPage.SubstituteApplied += (_, option) =>
            {
                row.AppliedSubstitute = option;
                RefreshIngredientsList();
            };

            await Navigation.PushAsync(substitutesPage);
        }

        private void OnUndoAllClicked(object? sender, EventArgs e)
        {
            foreach (var row in _ingredientRows)
                row.AppliedSubstitute = null;

            RefreshIngredientsList();
        }

        private async void OnViewShoppingListClicked(object? sender, EventArgs e)
        {
            var shoppingList = ShoppingListService.Generate(
                _recipe.Name, _ingredientRows, _baselineServings, _currentServings);

            await Navigation.PushAsync(new ShoppingListPage(new List<ShoppingList> { shoppingList }));
        }

        // CollectionView does not automatically refresh item display when a property
        // on a plain (non-INotifyPropertyChanged) item changes, so every row is
        // recalculated for the current servings and the list is rebound after any change.
        private void RefreshIngredientsList()
        {
            foreach (var row in _ingredientRows)
                row.Refresh(_baselineServings, _currentServings);

            IngredientsCollectionView.ItemsSource = null;
            IngredientsCollectionView.ItemsSource = _ingredientRows;

            UndoAllButton.IsVisible = _ingredientRows.Any(r => r.IsSubstituted);

            // Keep the session store's copy of this recipe's shopping list in sync with
            // every serving/substitution change, so "combine shopping lists" (from the
            // Home screen) never uses stale data.
            var shoppingList = ShoppingListService.Generate(_recipe.Name, _ingredientRows, _baselineServings, _currentServings);
            RecipeSessionStore.UpdateShoppingList(_recipe.Name, shoppingList);
        }
    }
}
