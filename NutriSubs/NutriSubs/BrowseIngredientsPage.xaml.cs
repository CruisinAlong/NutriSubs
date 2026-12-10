using NutriSubs.Data.Entities;
using NutriSubs.Data.Repositories;
using NutriSubs.Services;

namespace NutriSubs
{
    public partial class BrowseIngredientsPage : ContentPage
    {
        private readonly IIngredientRepository _ingredientRepository;
        private readonly ISubstitutionLookupService _lookupService;
        private List<IngredientDisplayItem> _allIngredients = new();

        public BrowseIngredientsPage(IIngredientRepository ingredientRepository, ISubstitutionLookupService lookupService)
        {
            InitializeComponent();
            _ingredientRepository = ingredientRepository;
            _lookupService = lookupService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAsync();
        }

        private async Task LoadAsync()
        {
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            EmptyStateLabel.IsVisible = false;
            IngredientsCollectionView.IsVisible = false;

            try
            {
                var ingredients = await _ingredientRepository.GetAllActiveAsync();

                _allIngredients = ingredients
                    .OrderBy(i => i.Name)
                    .Select(ToDisplayItem)
                    .ToList();

                ApplyFilter(FilterEntry.Text);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[NutriSubs] Failed to load ingredients: {ex}");
                EmptyStateLabel.Text = "Something went wrong while loading ingredients. Please try again later.";
                EmptyStateLabel.IsVisible = true;
            }
            finally
            {
                LoadingIndicator.IsVisible = false;
                LoadingIndicator.IsRunning = false;
            }
        }

        private void OnFilterTextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilter(e.NewTextValue);
        }

        private void ApplyFilter(string? filterText)
        {
            var filtered = string.IsNullOrWhiteSpace(filterText)
                ? _allIngredients
                : _allIngredients
                    .Where(i => i.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            IngredientsCollectionView.ItemsSource = filtered;
            IngredientsCollectionView.IsVisible = filtered.Count > 0;
            EmptyStateLabel.IsVisible = filtered.Count == 0;
        }

        private async void OnIngredientTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is not IngredientDisplayItem item)
                return;

            await Navigation.PushAsync(new SubstitutesPage(_lookupService, item.Name));
        }

        private static IngredientDisplayItem ToDisplayItem(IngredientEntity ingredient)
        {
            return new IngredientDisplayItem
            {
                Name = ingredient.Name,
                Category = ingredient.Category
            };
        }

        private class IngredientDisplayItem
        {
            public required string Name { get; init; }
            public string? Category { get; init; }
            public bool HasCategory => !string.IsNullOrWhiteSpace(Category);
        }
    }
}
