namespace NutriSubs.Models
{
    // One consolidated shopping list entry. Represents a single ingredient to buy,
    // optionally combined from multiple recipes when units are compatible.
    public class ShoppingListEntry
    {
        public required string IngredientName { get; init; }

        // Display-ready quantity + unit text (e.g. "2 1/2 cups"), or empty when no
        // reliable quantity could be determined (ingredient name is still shown).
        public string QuantityDisplay { get; set; } = string.Empty;

        // Raw numeric quantity + normalized unit, used only to combine entries across
        // recipes when units match. Null when the quantity could not be determined.
        public decimal? Quantity { get; set; }

        public string? Unit { get; set; }

        // Names of the recipes this entry's quantity was drawn from, preserved so the
        // combined list can still show where each ingredient came from.
        public List<string> SourceRecipeNames { get; } = new();

        // True when this entry represents a substitute, rather than an unchanged
        // original ingredient (purely informational - still shown as a normal item).
        public bool IsSubstitute { get; set; }
    }

    // A shopping list generated from one or more adjusted recipes (substitutions +
    // current serving counts applied). Display-only: no checkboxes, pricing, or
    // per-item editing, per the current scope of this feature.
    public class ShoppingList
    {
        public required List<string> SourceRecipeNames { get; init; }

        public required List<ShoppingListEntry> Entries { get; init; }
    }
}
