using NutriSubs.Models;

namespace NutriSubs.Services
{
    // Builds and combines shopping lists from the current (adjusted) state of one or more
    // recipes. Always reads from IngredientRowViewModel.Refresh()'d state - the same
    // scaled quantities and applied substitutions currently shown on the Recipe screen -
    // so a shopping list can never silently reflect stale servings or substitutions.
    public static class ShoppingListService
    {
        // Generates a shopping list for a single recipe from its current ingredient rows.
        // Substituted ingredients contribute their substitute component(s) instead of the
        // original ingredient; unchanged ingredients are included as-is.
        public static ShoppingList Generate(
            string recipeName,
            IEnumerable<IngredientRowViewModel> ingredientRows,
            int baselineServings,
            int currentServings)
        {
            var entries = new List<ShoppingListEntry>();

            foreach (var row in ingredientRows)
            {
                // Always recalculated from the original parsed quantity and the current
                // servings - never from a previously scaled value - so the list always
                // matches what the Recipe screen is currently showing.
                var scaledOriginalQuantity = QuantityScalingService.Scale(
                    row.ParsedOriginal.Quantity, baselineServings, currentServings);

                if (row.AppliedSubstitute is null)
                {
                    entries.Add(new ShoppingListEntry
                    {
                        IngredientName = row.ParsedOriginal.IngredientName.Length > 0
                            ? row.ParsedOriginal.IngredientName
                            : row.OriginalText,
                        Quantity = scaledOriginalQuantity,
                        Unit = row.ParsedOriginal.Unit ?? row.ParsedOriginal.OriginalUnitText,
                        QuantityDisplay = QuantityScalingService.FormatQuantityAndUnit(
                            scaledOriginalQuantity, row.ParsedOriginal.Unit ?? row.ParsedOriginal.OriginalUnitText),
                        IsSubstitute = false,
                    }.WithSource(recipeName));

                    continue;
                }

                // Substituted: the original ingredient is excluded and replaced by its
                // substitute component(s), using only the ratio recorded in the database.
                foreach (var component in row.AppliedSubstitute.Components)
                {
                    var substituteQuantity = QuantityScalingService.ApplyRatio(
                        scaledOriginalQuantity, component.RatioNumerator, component.RatioDenominator);

                    entries.Add(new ShoppingListEntry
                    {
                        IngredientName = component.IngredientName,
                        Quantity = substituteQuantity,
                        Unit = component.SubstituteUnit,
                        QuantityDisplay = QuantityScalingService.FormatQuantityAndUnit(substituteQuantity, component.SubstituteUnit),
                        IsSubstitute = true,
                    }.WithSource(recipeName));
                }
            }

            return new ShoppingList
            {
                SourceRecipeNames = new List<string> { recipeName },
                Entries = CombineWithinSingleList(entries),
            };
        }

        // Combines shopping lists from multiple recipes into one consolidated list.
        // Entries are combined only when the ingredient name matches (case-insensitive)
        // AND both entries have the same unit - incompatible or unknown units are kept as
        // separate entries rather than guessing at a conversion.
        public static ShoppingList Combine(IEnumerable<ShoppingList> lists)
        {
            var allEntries = new List<ShoppingListEntry>();
            var sourceRecipeNames = new List<string>();

            foreach (var list in lists)
            {
                allEntries.AddRange(list.Entries);
                foreach (var name in list.SourceRecipeNames)
                    if (!sourceRecipeNames.Contains(name))
                        sourceRecipeNames.Add(name);
            }

            return new ShoppingList
            {
                SourceRecipeNames = sourceRecipeNames,
                Entries = CombineWithinSingleList(allEntries),
            };
        }

        // Groups entries by (ingredient name, unit) so quantities are only ever added
        // together when the units are identical - no unreliable unit conversions are
        // performed. Entries with no determinable quantity, or whose unit differs from
        // another entry of the same ingredient, are kept as separate line items.
        private static List<ShoppingListEntry> CombineWithinSingleList(List<ShoppingListEntry> entries)
        {
            var combined = new List<ShoppingListEntry>();

            var groups = entries.GroupBy(e => (
                Name: e.IngredientName.Trim().ToLowerInvariant(),
                Unit: e.Unit?.Trim().ToLowerInvariant() ?? string.Empty,
                HasQuantity: e.Quantity.HasValue));

            foreach (var group in groups)
            {
                if (!group.Key.HasQuantity)
                {
                    // No reliable quantity to combine - keep each as its own entry so the
                    // user still sees every ingredient they need to buy.
                    combined.AddRange(group);
                    continue;
                }

                var first = group.First();
                var totalQuantity = group.Sum(e => e.Quantity ?? 0);

                var mergedEntry = new ShoppingListEntry
                {
                    IngredientName = first.IngredientName,
                    Quantity = totalQuantity,
                    Unit = first.Unit,
                    QuantityDisplay = QuantityScalingService.FormatQuantityAndUnit(totalQuantity, first.Unit),
                    IsSubstitute = group.Any(e => e.IsSubstitute),
                };

                foreach (var entry in group)
                foreach (var source in entry.SourceRecipeNames)
                    if (!mergedEntry.SourceRecipeNames.Contains(source))
                        mergedEntry.SourceRecipeNames.Add(source);

                combined.Add(mergedEntry);
            }

            return combined;
        }

        private static ShoppingListEntry WithSource(this ShoppingListEntry entry, string recipeName)
        {
            entry.SourceRecipeNames.Add(recipeName);
            return entry;
        }
    }
}
