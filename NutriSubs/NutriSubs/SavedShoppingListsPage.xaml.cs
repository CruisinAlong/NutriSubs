using NutriSubs.Data.Entities;
using NutriSubs.Data.Repositories;

namespace NutriSubs
{
    public partial class SavedShoppingListsPage : ContentPage
    {
        private ISavedShoppingListRepository? _repository;

        public SavedShoppingListsPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            _repository ??= Handler?.MauiContext?.Services.GetService<ISavedShoppingListRepository>();

            if (_repository is null)
            {
                EmptyStateLabel.IsVisible = true;
                SavedListsCollectionView.IsVisible = false;
                return;
            }

            try
            {
                var saved = await _repository.GetAllAsync();

                if (saved.Count == 0)
                {
                    EmptyStateLabel.IsVisible = true;
                    SavedListsCollectionView.IsVisible = false;
                    return;
                }

                EmptyStateLabel.IsVisible = false;
                SavedListsCollectionView.IsVisible = true;
                SavedListsCollectionView.ItemsSource = saved.Select(ToDisplayItem).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[NutriSubs] Failed to load saved shopping lists: {ex}");
                EmptyStateLabel.Text = "Something went wrong while loading saved shopping lists.";
                EmptyStateLabel.IsVisible = true;
                SavedListsCollectionView.IsVisible = false;
            }
        }

        private async void OnOpenClicked(object? sender, EventArgs e)
        {
            if (sender is not Button { CommandParameter: SavedShoppingListDisplayItem item })
                return;

            await Navigation.PushAsync(new ShoppingListPage(item.Entity));
        }

        private static SavedShoppingListDisplayItem ToDisplayItem(SavedShoppingListEntity entity)
        {
            return new SavedShoppingListDisplayItem
            {
                Entity = entity,
                Name = entity.Name,
                CreatedAtDisplay = $"Saved {entity.CreatedAt.ToLocalTime():g}",
            };
        }

        private class SavedShoppingListDisplayItem
        {
            public required SavedShoppingListEntity Entity { get; init; }
            public string Name { get; set; } = string.Empty;
            public string CreatedAtDisplay { get; set; } = string.Empty;
        }
    }
}
