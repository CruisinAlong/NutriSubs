using NutriSubs.Data.Entities;
using NutriSubs.Services;

namespace NutriSubs
{
    public partial class SubstitutesPage : ContentPage
    {
        private readonly ISubstitutionLookupService _lookupService;
        private string _ingredientText;

        // Invoked when the user taps "Use this substitute" on an option. The RecipePage
        // (or any other caller) hooks into this to apply the chosen substitute back onto
        // the displayed recipe, without this page needing to know about Recipe/ingredient
        // row state directly.
        public event EventHandler<SubstitutionOption>? SubstituteApplied;

        public SubstitutesPage(ISubstitutionLookupService lookupService, string ingredientText)
        {
            InitializeComponent();
            _lookupService = lookupService;
            _ingredientText = ingredientText;
            Title = $"Substitutes for {ingredientText}";
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAsync();
        }

        private async void OnManualSearchClicked(object? sender, EventArgs e)
        {
            var manualText = ManualIngredientEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(manualText))
                return;

            _ingredientText = manualText;
            Title = $"Substitutes for {_ingredientText}";
            await LoadAsync();
        }

        private async void OnApplySubstituteClicked(object? sender, EventArgs e)
        {
            if (sender is not Button { CommandParameter: SubstitutionDisplayItem item })
                return;

            SubstituteApplied?.Invoke(this, item.Option);
            await Navigation.PopAsync();
        }

        private async Task LoadAsync()
        {
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            EmptyStateLayout.IsVisible = false;
            ResultsCollectionView.IsVisible = false;

            try
            {
                var result = await _lookupService.FindSubstitutesAsync(_ingredientText);

                if (!result.IngredientFound)
                {
                    // Automatic recognition failed: the always-visible manual-entry box below
                    // lets the user retype/clarify the ingredient name and retry the lookup.
                    EmptyStateLabel.Text = $"We don't recognize \"{_ingredientText}\" yet. Try typing it a different way below.";
                    EmptyStateLayout.IsVisible = true;
                    return;
                }

                if (result.Options.Count == 0)
                {
                    EmptyStateLabel.Text = $"No verified substitutes are available for {result.ResolvedIngredientName} yet.";
                    EmptyStateLayout.IsVisible = true;
                    return;
                }

                ResultsCollectionView.ItemsSource = result.Options.Select(ToDisplayItem).ToList();
                ResultsCollectionView.IsVisible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[NutriSubs] Substitution lookup failed: {ex}");
                EmptyStateLabel.Text = "Something went wrong while looking up substitutes. Please try again later.";
                EmptyStateLayout.IsVisible = true;
            }
            finally
            {
                LoadingIndicator.IsVisible = false;
                LoadingIndicator.IsRunning = false;
            }
        }

        private static SubstitutionDisplayItem ToDisplayItem(SubstitutionOption option)
        {
            var replacementText = string.Join(" + ", option.Components.Select(c =>
                $"{c.RatioNumerator}/{c.RatioDenominator} {c.SubstituteUnit ?? string.Empty} {c.IngredientName}".Trim()));

            return new SubstitutionDisplayItem
            {
                Option = option,
                ReplacementText = replacementText,
                Instructions = option.Instructions,
                FlavorImpact = option.FlavorImpact,
                TextureImpact = option.TextureImpact,
                Limitations = option.Limitations,
                SourceName = option.SourceName,
                IsInferredReverse = option.IsInferredReverse
            };
        }

        private class SubstitutionDisplayItem
        {
            public required SubstitutionOption Option { get; init; }
            public string ReplacementText { get; set; } = string.Empty;
            public string? Instructions { get; set; }
            public string? FlavorImpact { get; set; }
            public string? TextureImpact { get; set; }
            public string? Limitations { get; set; }
            public string? SourceName { get; set; }
            public bool IsInferredReverse { get; set; }

            // The substitution data model has no price field, so this is always shown
            // rather than fabricating a price. Kept as a property (rather than a literal
            // XAML string) so this can be hidden later if pricing is ever added.
            public bool ShowNoPriceNote => true;
        }
    }
}
