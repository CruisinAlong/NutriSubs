using NutriSubs.Models;
using NutriSubs.Services;

namespace NutriSubs
{
    public partial class CombineShoppingListsPage : ContentPage
    {
        public CombineShoppingListsPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            var recipeNames = RecipeSessionStore.GetRecipeNamesWithShoppingLists().ToList();

            if (recipeNames.Count == 0)
            {
                EmptyStateLabel.IsVisible = true;
                RecipeNamesCollectionView.IsVisible = false;
                return;
            }

            EmptyStateLabel.IsVisible = false;
            RecipeNamesCollectionView.IsVisible = true;
            RecipeNamesCollectionView.ItemsSource = recipeNames;
        }

        private async void OnCombineClicked(object? sender, EventArgs e)
        {
            var selected = RecipeNamesCollectionView.SelectedItems?
                .OfType<string>()
                .ToList() ?? new List<string>();

            if (selected.Count == 0)
            {
                await DisplayAlert("Combine Shopping Lists", "Please select at least one recipe.", "OK");
                return;
            }

            var shoppingLists = RecipeSessionStore.GetShoppingLists(selected);

            await Navigation.PushAsync(new ShoppingListPage(shoppingLists));
        }
    }
}
