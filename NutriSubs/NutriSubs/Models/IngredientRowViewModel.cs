using NutriSubs.Services;

using NutriSubs.Services;

namespace NutriSubs.Models
{
    // Per-session, in-memory view of a single recipe ingredient line, tracking whether
    // the user has applied a substitute and reflecting the current serving-size scaling.
    // The original imported/sample Recipe.Ingredients list is never mutated; this class
    // is the only place substitution + scaling state lives, so switching substitutes,
    // changing servings, or undoing is always possible and the original text is never lost.
    public class IngredientRowViewModel
    {
        // The exact original ingredient line as imported/authored (e.g. "2 cups milk").
        public required string OriginalText { get; init; }

        // Parsed once from OriginalText. Never re-parsed from an already-scaled value,
        // so repeated serving changes never compound rounding/multiplication errors.
        public required ParsedIngredient ParsedOriginal { get; init; }

        public SubstitutionOption? AppliedSubstitute { get; set; }

        public bool IsSubstituted => AppliedSubstitute is not null;

        // Recomputed display text for the current servings (set via Refresh).
        public string DisplayText { get; private set; } = string.Empty;

        // The original ingredient line, scaled to the current servings, always available
        // even when a substitute is applied (so the user can still see what it replaced).
        public string ScaledOriginalText { get; private set; } = string.Empty;

        // Cooking guidance for the applied substitute, or null when no substitute is applied.
        // Never invented - only built from fields already present in the substitution record.
        public string? GuidanceText { get; private set; }

        // Recalculates DisplayText/ScaledOriginalText/GuidanceText for the given servings.
        // baselineServings is always the recipe's original (imported) serving count;
        // currentServings is the user's adjusted serving count. Always calculated from the
        // original parsed quantity, never from a previously-scaled value.
        public void Refresh(int baselineServings, int currentServings)
        {
            var scaledOriginalQuantity = QuantityScalingService.Scale(ParsedOriginal.Quantity, baselineServings, currentServings);

            ScaledOriginalText = BuildIngredientLine(ParsedOriginal, scaledOriginalQuantity);

            if (AppliedSubstitute is null)
            {
                DisplayText = ScaledOriginalText;
                GuidanceText = null;
                return;
            }

            var substituteText = BuildSubstituteLine(AppliedSubstitute, scaledOriginalQuantity);
            DisplayText = $"{ScaledOriginalText} ? {substituteText}";
            GuidanceText = BuildGuidanceText(AppliedSubstitute);
        }

        private static string BuildIngredientLine(ParsedIngredient parsed, decimal? quantity)
        {
            // If parsing couldn't recover a usable quantity (missing, ambiguous, or
            // non-numeric), fall back to the original text verbatim rather than guessing.
            if (quantity is null)
                return parsed.OriginalText;

            var quantityAndUnit = QuantityScalingService.FormatQuantityAndUnit(quantity, parsed.Unit ?? parsed.OriginalUnitText);

            var line = string.IsNullOrEmpty(quantityAndUnit)
                ? parsed.IngredientName
                : $"{quantityAndUnit} {parsed.IngredientName}";

            var trailingParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(parsed.Preparation))
                trailingParts.Add(parsed.Preparation!);
            if (!string.IsNullOrWhiteSpace(parsed.AdditionalDescription))
                trailingParts.Add(parsed.AdditionalDescription!);

            return trailingParts.Count == 0
                ? line
                : $"{line}, {string.Join(", ", trailingParts)}";
        }

        private static string BuildSubstituteLine(SubstitutionOption option, decimal? scaledOriginalQuantity)
        {
            var parts = option.Components.Select(component =>
            {
                // Only ever applies the ratio recorded in the database; never invents one.
                var substituteQuantity = QuantityScalingService.ApplyRatio(
                    scaledOriginalQuantity, component.RatioNumerator, component.RatioDenominator);

                var unit = component.SubstituteUnit;
                var quantityAndUnit = QuantityScalingService.FormatQuantityAndUnit(substituteQuantity, unit);

                return string.IsNullOrEmpty(quantityAndUnit)
                    ? component.IngredientName
                    : $"{quantityAndUnit} {component.IngredientName}";
            });

            return string.Join(" + ", parts);
        }

        private static string? BuildGuidanceText(SubstitutionOption option)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(option.Instructions))
                parts.Add(option.Instructions!);
            if (!string.IsNullOrWhiteSpace(option.FlavorImpact))
                parts.Add($"Flavor: {option.FlavorImpact}");
            if (!string.IsNullOrWhiteSpace(option.TextureImpact))
                parts.Add($"Texture: {option.TextureImpact}");
            if (!string.IsNullOrWhiteSpace(option.Limitations))
                parts.Add($"Note: {option.Limitations}");

            // Only state "no guidance available" when a substitute is actually applied but
            // the database genuinely has nothing recorded - never invent guidance to fill the gap.
            return parts.Count == 0
                ? "No additional preparation guidance is available for this substitute."
                : string.Join(" \u2022 ", parts);
        }
    }
}
