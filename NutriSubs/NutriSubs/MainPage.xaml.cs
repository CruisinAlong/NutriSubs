using NutriSubs.Models;
using NutriSubs.Data.Repositories;
using NutriSubs.Services;

namespace NutriSubs
{
    public partial class MainPage : ContentPage
    {
        private readonly RecipeImportService _recipeImportService = new();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnImportRecipeClicked(object? sender, EventArgs e)
        {
            var url = RecipeUrlEntry.Text;

            if (string.IsNullOrWhiteSpace(url))
            {
                await DisplayAlert("Import Recipe", "Please paste a recipe URL before importing.", "OK");
                return;
            }

            ImportRecipeButton.IsEnabled = false;
            ImportRecipeButton.Text = "Importing...";

            try
            {
                var recipe = await _recipeImportService.ImportFromUrlAsync(url);
                await Navigation.PushAsync(new RecipePage(recipe));
            }
            catch (RecipeImportException ex)
            {
                await DisplayAlert("Import Recipe", ex.Message, "OK");
            }
            catch (Exception)
            {
                // Catch-all so an unexpected error never crashes the app during import.
                await DisplayAlert("Import Recipe", "Something went wrong while importing this recipe. Please try a different URL.", "OK");
            }
            finally
            {
                ImportRecipeButton.IsEnabled = true;
                ImportRecipeButton.Text = "Import Recipe";
            }
        }

        private async void OnSearchIngredientClicked(object? sender, EventArgs e)
        {
            var ingredientText = IngredientSearchEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(ingredientText))
            {
                await DisplayAlert("Find a Substitute", "Please enter an ingredient to search for.", "OK");
                return;
            }

            var lookupService = Handler?.MauiContext?.Services.GetService<ISubstitutionLookupService>();

            if (lookupService is null)
            {
                await DisplayAlert("Find a Substitute", "The substitution feature is unavailable right now.", "OK");
                return;
            }

            await Navigation.PushAsync(new SubstitutesPage(lookupService, ingredientText));
        }

        private async void OnBrowseIngredientsClicked(object? sender, EventArgs e)
        {
            var ingredientRepository = Handler?.MauiContext?.Services.GetService<IIngredientRepository>();
            var lookupService = Handler?.MauiContext?.Services.GetService<ISubstitutionLookupService>();

            if (ingredientRepository is null || lookupService is null)
            {
                await DisplayAlert("Browse Ingredients", "This feature is unavailable right now.", "OK");
                return;
            }

            await Navigation.PushAsync(new BrowseIngredientsPage(ingredientRepository, lookupService));
        }

        private async void OnCombineShoppingListsClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new CombineShoppingListsPage());
        }

        private async void OnSavedShoppingListsClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new SavedShoppingListsPage());
        }
    }
}
