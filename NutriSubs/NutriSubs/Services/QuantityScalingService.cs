using System.Globalization;
using NutriSubs.Models;

namespace NutriSubs.Services
{
    // Scales a parsed ingredient quantity by a serving-size ratio and formats the result
    // for display. Deterministic, UI-independent, and reused by both the Recipe screen
    // and (later) shopping list generation so the same number always appears everywhere.
    public static class QuantityScalingService
    {
        // Scales a single quantity value by servingsRatio = currentServings / baselineServings.
        // Returns null if the value is null (caller should fall back to displaying the
        // original text unscaled rather than inventing a quantity).
        public static decimal? Scale(decimal? value, int baselineServings, int currentServings)
        {
            if (value is null)
                return null;

            if (baselineServings <= 0)
                baselineServings = 1;

            if (currentServings <= 0)
                currentServings = 1;

            return value.Value * currentServings / baselineServings;
        }

        // Formats a scaled quantity for display: whole numbers with no decimal point,
        // common fractions (1/4, 1/3, 1/2, 2/3, 3/4) rendered as mixed numbers, and
        // anything else rounded to at most two decimal places with trailing zeros trimmed.
        public static string Format(decimal value)
        {
            if (value < 0)
                value = 0;

            var whole = Math.Floor(value);
            var fraction = value - whole;

            const decimal tolerance = 0.02m;
            var fractionLabel = fraction switch
            {
                _ when fraction <= tolerance => null,
                _ when Math.Abs(fraction - 0.25m) <= tolerance => "1/4",
                _ when Math.Abs(fraction - (1m / 3m)) <= tolerance => "1/3",
                _ when Math.Abs(fraction - 0.5m) <= tolerance => "1/2",
                _ when Math.Abs(fraction - (2m / 3m)) <= tolerance => "2/3",
                _ when Math.Abs(fraction - 0.75m) <= tolerance => "3/4",
                _ when fraction >= (1 - tolerance) => null, // rounds up into the whole part below
                _ => null
            };

            // Round the "whole up" case (e.g. 1.99 -> 2) before formatting.
            if (fractionLabel is null && fraction >= (1 - tolerance) && fraction > tolerance)
                whole += 1;

            if (fractionLabel is null)
            {
                // No recognizable simple fraction: fall back to a clean decimal (avoids
                // "1.666666667"-style noise) with trailing zeros trimmed.
                var rounded = Math.Round(value, 2, MidpointRounding.AwayFromZero);
                return rounded.ToString("0.##", CultureInfo.InvariantCulture);
            }

            if (whole <= 0)
                return fractionLabel;

            return $"{whole:0} {fractionLabel}";
        }

        // Applies a substitution component's ratio (RatioNumerator/RatioDenominator) to an
        // already serving-scaled original quantity. Only ever multiplies by the ratio from
        // the database; never invents or guesses a conversion factor.
        public static decimal? ApplyRatio(decimal? scaledOriginalQuantity, int ratioNumerator, int ratioDenominator)
        {
            if (scaledOriginalQuantity is null)
                return null;

            if (ratioDenominator == 0)
                return scaledOriginalQuantity;

            return scaledOriginalQuantity.Value * ratioNumerator / ratioDenominator;
        }

        // Produces a display-ready quantity+unit prefix (e.g. "2 1/2 cups"), or an empty
        // string if there is no quantity to show (caller should just show the ingredient name).
        public static string FormatQuantityAndUnit(decimal? quantity, string? unit)
        {
            if (quantity is null)
                return string.Empty;

            var formattedQuantity = Format(quantity.Value);
            return string.IsNullOrWhiteSpace(unit)
                ? formattedQuantity
                : $"{formattedQuantity} {unit}";
        }
    }
}
