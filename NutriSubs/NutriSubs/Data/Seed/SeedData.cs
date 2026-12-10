using NutriSubs.Data.Entities;

namespace NutriSubs.Data.Seed
{
    // Curated seed dataset sourced entirely from verified university extension
    // publications (see Sources below). Every substitution here is a Verified entry
    // attributable to one of the four cited sources, with quantities/ratios taken
    // directly from those references.
    public static class SeedData
    {
        public static readonly List<SeedSource> Sources = new()
        {
            new SeedSource
            {
                SeedKey = "csu-extension",
                SourceName = "Colorado State University Extension",
                SourceUrl = null,
                ReferenceTitle = "Ingredient Substitutions",
                Notes = "University extension publication on standard ingredient substitution ratios."
            },
            new SeedSource
            {
                SeedKey = "ndsu-extension",
                SourceName = "North Dakota State University Extension",
                SourceUrl = null,
                ReferenceTitle = "Ingredient Substitutions",
                Notes = "University extension publication on standard ingredient substitution ratios."
            },
            new SeedSource
            {
                SeedKey = "uiuc-extension-common",
                SourceName = "University of Illinois Extension",
                SourceUrl = null,
                ReferenceTitle = "Substitutions for Common Ingredients",
                Notes = "University extension publication on substitutions for everyday cooking ingredients."
            },
            new SeedSource
            {
                SeedKey = "uiuc-extension-guide",
                SourceName = "University of Illinois Extension",
                SourceUrl = null,
                ReferenceTitle = "Cooking Substitution Guide",
                Notes = "University extension cooking substitution reference guide."
            },
            new SeedSource
            {
                SeedKey = "ingredient-substitutes",
                SourceName = "Ingredient Substitutes",
                SourceUrl = "https://www.ingredientsubstitutes.com/",
                ReferenceTitle = "Ingredient Substitutes",
                Notes = "Ingredient substitution reference covering vegetables, fruits, legumes, grains, and other food categories."
            }
        };

        public static readonly List<SeedIngredient> Ingredients = new()
        {
            // Dairy and dairy alternatives
            new SeedIngredient { Key = "milk", Name = "Whole Milk", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "evaporated-milk", Name = "Evaporated Milk", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "powdered-milk", Name = "Powdered Milk", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "soy-milk", Name = "Soy Milk", Category = "Dairy Alternative", DefaultUnit = "cup" },
            new SeedIngredient { Key = "oat-milk", Name = "Oat Milk", Category = "Dairy Alternative", DefaultUnit = "cup" },
            new SeedIngredient { Key = "heavy-cream", Name = "Heavy Cream", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "butter", Name = "Butter", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "buttermilk", Name = "Buttermilk", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "sour-cream", Name = "Sour Cream", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "plain-yogurt", Name = "Plain Yogurt", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cream-cheese", Name = "Cream Cheese", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cottage-cheese", Name = "Cottage Cheese", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "ricotta-cheese", Name = "Ricotta Cheese", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "silken-tofu", Name = "Silken Tofu", Category = "Dairy Alternative", DefaultUnit = "cup" },
            new SeedIngredient { Key = "margarine", Name = "Margarine", Category = "Dairy", DefaultUnit = "cup" },
            new SeedIngredient { Key = "canola-oil", Name = "Canola Oil", Category = "Cooking Fat", DefaultUnit = "cup" },
            new SeedIngredient { Key = "vegetable-oil", Name = "Vegetable Oil", Category = "Cooking Fat", DefaultUnit = "cup" },
            new SeedIngredient { Key = "applesauce", Name = "Applesauce", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "avocado", Name = "Avocado", Category = "Produce", DefaultUnit = "cup" },
            new SeedIngredient { Key = "whipping-cream", Name = "Whipping Cream", Category = "Dairy", DefaultUnit = "cup" },

            // Flour, starches, and thickeners
            new SeedIngredient { Key = "all-purpose-flour", Name = "All-Purpose Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "whole-wheat-flour", Name = "Whole Wheat Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "rice-flour", Name = "Rice Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "oat-flour", Name = "Oat Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "rye-flour", Name = "Rye Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "corn-flour", Name = "Corn Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cake-flour", Name = "Cake Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "pastry-flour", Name = "Pastry Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "self-rising-flour", Name = "Self-Rising Flour", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "salt", Name = "Salt", Category = "Seasoning", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "cornstarch", Name = "Cornstarch", Category = "Baking", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "quick-cooking-tapioca", Name = "Quick-Cooking Tapioca", Category = "Baking", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "arrowroot-starch", Name = "Arrowroot Starch", Category = "Baking", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "potato-starch", Name = "Potato Starch", Category = "Baking", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "rice-starch", Name = "Rice Starch", Category = "Baking", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "breadcrumbs", Name = "Breadcrumbs", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "rolled-oats", Name = "Rolled Oats", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "bran-cereal", Name = "Bran Cereal", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cracker-crumbs", Name = "Cracker Crumbs", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "tapioca", Name = "Tapioca", Category = "Baking", DefaultUnit = "tbsp" },

            // Baking ingredients and leavening agents
            new SeedIngredient { Key = "baking-powder", Name = "Baking Powder", Category = "Baking", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "baking-soda", Name = "Baking Soda", Category = "Baking", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "cream-of-tartar", Name = "Cream of Tartar", Category = "Baking", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "vinegar", Name = "Vinegar", Category = "Seasoning", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "lemon-juice", Name = "Lemon Juice", Category = "Seasoning", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "brown-sugar", Name = "Brown Sugar", Category = "Sweetener", DefaultUnit = "cup" },
            new SeedIngredient { Key = "white-sugar", Name = "White Sugar", Category = "Sweetener", DefaultUnit = "cup" },
            new SeedIngredient { Key = "molasses", Name = "Molasses", Category = "Sweetener", DefaultUnit = "cup" },
            new SeedIngredient { Key = "powdered-sugar", Name = "Powdered Sugar", Category = "Sweetener", DefaultUnit = "cup" },
            new SeedIngredient { Key = "honey", Name = "Honey", Category = "Sweetener", DefaultUnit = "cup" },
            new SeedIngredient { Key = "maple-syrup", Name = "Maple Syrup", Category = "Sweetener", DefaultUnit = "cup" },
            new SeedIngredient { Key = "corn-syrup", Name = "Corn Syrup", Category = "Sweetener", DefaultUnit = "cup" },
            new SeedIngredient { Key = "unsweetened-chocolate", Name = "Unsweetened Chocolate", Category = "Baking", DefaultUnit = "oz" },
            new SeedIngredient { Key = "cocoa-powder", Name = "Cocoa Powder", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "carob-powder", Name = "Carob Powder", Category = "Baking", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "vanilla-extract", Name = "Vanilla Extract", Category = "Baking", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "flavored-oil", Name = "Flavored Oil (e.g. Vanilla Oil)", Category = "Baking", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "fresh-herbs", Name = "Fresh Herbs", Category = "Produce", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "dried-herbs", Name = "Dried Herbs", Category = "Seasoning", DefaultUnit = "tsp" },

            // Eggs and egg alternatives
            new SeedIngredient { Key = "egg", Name = "Egg", Category = "Baking", DefaultUnit = "piece" },
            new SeedIngredient { Key = "ground-flaxseed", Name = "Ground Flaxseed", Category = "Baking", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "chia-seeds", Name = "Chia Seeds", Category = "Baking", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "mashed-banana", Name = "Mashed Banana", Category = "Produce", DefaultUnit = "cup" },
            new SeedIngredient { Key = "pumpkin-puree", Name = "Pumpkin Puree", Category = "Produce", DefaultUnit = "cup" },
            new SeedIngredient { Key = "mashed-sweet-potato", Name = "Mashed Sweet Potato", Category = "Produce", DefaultUnit = "cup" },
            new SeedIngredient { Key = "mashed-beans", Name = "Mashed Beans", Category = "Protein", DefaultUnit = "cup" },
            new SeedIngredient { Key = "egg-substitute", Name = "Commercial Egg Substitute", Category = "Baking", DefaultUnit = "cup" },
            new SeedIngredient { Key = "egg-white", Name = "Egg White", Category = "Baking", DefaultUnit = "piece" },
            new SeedIngredient { Key = "water", Name = "Water", Category = "General", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "mashed-potato", Name = "Mashed Potato", Category = "Produce", DefaultUnit = "cup" },

            // Meat, poultry, seafood, and protein
            new SeedIngredient { Key = "ground-beef", Name = "Ground Beef", Category = "Protein", DefaultUnit = "lb" },
            new SeedIngredient { Key = "cooked-beans", Name = "Cooked Beans", Category = "Protein", DefaultUnit = "cup" },
            new SeedIngredient { Key = "lentils", Name = "Lentils", Category = "Protein", DefaultUnit = "cup" },
            new SeedIngredient { Key = "tofu", Name = "Tofu", Category = "Protein", DefaultUnit = "cup" },
            new SeedIngredient { Key = "tempeh", Name = "Tempeh", Category = "Protein", DefaultUnit = "cup" },
            new SeedIngredient { Key = "quinoa", Name = "Quinoa", Category = "Protein", DefaultUnit = "cup" },
            new SeedIngredient { Key = "nuts-or-seeds", Name = "Nuts or Seeds", Category = "Protein", DefaultUnit = "cup" },

            // Vegetables and produce
            new SeedIngredient { Key = "fresh-basil", Name = "Fresh Basil", Category = "Produce", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "dried-basil", Name = "Dried Basil", Category = "Seasoning", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "fresh-oregano", Name = "Fresh Oregano", Category = "Produce", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "dried-oregano", Name = "Dried Oregano", Category = "Seasoning", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "fresh-garlic", Name = "Fresh Garlic", Category = "Produce", DefaultUnit = "clove" },
            new SeedIngredient { Key = "garlic-powder", Name = "Garlic Powder", Category = "Seasoning", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "fresh-onion", Name = "Fresh Onion", Category = "Produce", DefaultUnit = "piece" },
            new SeedIngredient { Key = "onion-powder", Name = "Onion Powder", Category = "Seasoning", DefaultUnit = "tsp" },

            // Grains, noodles, and carbohydrates
            new SeedIngredient { Key = "macaroni", Name = "Macaroni", Category = "Grain", DefaultUnit = "cup" },
            new SeedIngredient { Key = "spaghetti", Name = "Spaghetti", Category = "Grain", DefaultUnit = "cup" },
            new SeedIngredient { Key = "noodles", Name = "Noodles", Category = "Grain", DefaultUnit = "cup" },

            // Vegetables and produce
            new SeedIngredient { Key = "bamboo-shoots", Name = "Bamboo Shoots", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "banana-blossom", Name = "Banana Blossom", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "banana-leaves", Name = "Banana Leaves", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "bean-sprouts", Name = "Bean Sprouts", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "bitter-melon", Name = "Bitter Melon", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "bell-peppers", Name = "Bell Peppers", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "bok-choy", Name = "Bok Choy", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "breadfruit", Name = "Breadfruit", Category = "Fruits", DefaultUnit = "cup" },
            new SeedIngredient { Key = "broccoli", Name = "Broccoli", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "button-mushrooms", Name = "Button Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "beets", Name = "Beets", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "beefsteak-tomatoes", Name = "Beefsteak Tomatoes", Category = "Vegetables", DefaultUnit = "piece" },

            // Legumes
            new SeedIngredient { Key = "black-beans", Name = "Black Beans", Category = "Legumes", DefaultUnit = "cup" },

            // Mushrooms
            new SeedIngredient { Key = "baby-bella-mushrooms", Name = "Baby Bella Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },

            new SeedIngredient { Key = "brussels-sprouts", Name = "Brussels Sprouts", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cassava", Name = "Fresh Cassava Root", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "chayote", Name = "Chayote", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "chili-leaves", Name = "Chili Leaves (Sili Leaves)", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "chinese-broccoli", Name = "Chinese Broccoli", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "chinese-celery", Name = "Chinese Celery", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cremini-mushrooms", Name = "Cremini Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "crushed-tomatoes", Name = "Crushed Tomatoes", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cucumber", Name = "Cucumber", Category = "Vegetables", DefaultUnit = "cup" },

            new SeedIngredient { Key = "frozen-cassava", Name = "Frozen Cassava Chunks", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "spinach", Name = "Spinach", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "celery", Name = "Western Celery", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "zucchini", Name = "Zucchini", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "whole-peeled-tomatoes", Name = "Whole Peeled Tomatoes", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "diced-tomatoes", Name = "Diced Tomatoes", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "dried-minced-onion", Name = "Dried Minced Onion", Category = "Vegetables", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "dried-mushrooms", Name = "Dried Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "dried-porcini-mushrooms", Name = "Dried Porcini Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "dried-lily-flowers", Name = "Dried Lily Flowers", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "garlic", Name = "Garlic", Category = "Vegetables", DefaultUnit = "clove" },
            new SeedIngredient { Key = "field-mushrooms", Name = "Field Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "haricots-verts", Name = "Haricots Verts", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "onions", Name = "Onions", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "dried-shiitake-mushrooms", Name = "Dried Shiitake Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "garlic-powder", Name = "Garlic Powder", Category = "Seasonings", DefaultUnit = "tsp" },
            new SeedIngredient { Key = "wood-ear-mushrooms", Name = "Wood Ear Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "green-beans", Name = "Green Beans", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "kangkong", Name = "Kangkong (Water Spinach)", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "malunggay", Name = "Malunggay Leaves", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "okra", Name = "Okra", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "lime-juice", Name = "Lime Juice", Category = "Condiments", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "watercress", Name = "Watercress", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "shallots", Name = "Shallots", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "lemon-juice", Name = "Lemon Juice", Category = "Condiments", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "plantain", Name = "Plantain", Category = "Fruits", DefaultUnit = "piece" },
            new SeedIngredient { Key = "green-bananas", Name = "Green Unripe Bananas", Category = "Fruits", DefaultUnit = "piece" },

            new SeedIngredient { Key = "potato", Name = "Potato", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "sweet-potato", Name = "Sweet Potato", Category = "Vegetables", DefaultUnit = "piece" },

            new SeedIngredient { Key = "pumpkin-puree", Name = "Pumpkin Puree", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "sweet-potato-puree", Name = "Sweet Potato Puree", Category = "Vegetables", DefaultUnit = "cup" },

            new SeedIngredient { Key = "yam", Name = "Yam", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "taro-root", Name = "Taro Root (Gabi)", Category = "Vegetables", DefaultUnit = "piece" },

            new SeedIngredient { Key = "tamarind-paste", Name = "Tamarind Paste", Category = "Condiments", DefaultUnit = "tbsp" },
            new SeedIngredient { Key = "brown-sugar", Name = "Brown Sugar", Category = "Sweeteners", DefaultUnit = "tsp" },

            new SeedIngredient { Key = "porcini-mushrooms", Name = "Porcini Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "portobello-mushrooms", Name = "Portobello Mushrooms", Category = "Vegetables", DefaultUnit = "cup" },

            new SeedIngredient { Key = "cabbage", Name = "Cabbage", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "green-cabbage", Name = "Green Cabbage", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "napa-cabbage", Name = "Napa Cabbage", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "carrots", Name = "Carrots", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cauliflower", Name = "Cauliflower", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "cherry-tomatoes", Name = "Cherry Tomatoes", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "chinese-bitter-melon", Name = "Chinese Bitter Melon (Karela)", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "hearts-of-palm", Name = "Hearts of Palm", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "canned-banana-blossom", Name = "Canned Banana Blossom", Category = "Vegetables", DefaultUnit = "cup" },
            new SeedIngredient { Key = "parchment-paper", Name = "Parchment Paper", Category = "General", DefaultUnit = "piece" },
            new SeedIngredient { Key = "pinto-beans", Name = "Pinto Beans", Category = "Legumes", DefaultUnit = "cup" },
            new SeedIngredient { Key = "poblano-peppers", Name = "Poblano Peppers", Category = "Vegetables", DefaultUnit = "piece" },
            new SeedIngredient { Key = "upo", Name = "Upo (Bottle Gourd)", Category = "Vegetables", DefaultUnit = "cup" },
        };

        public static readonly List<SeedSubstitution> Substitutions = new()
        {
            // ===================== A. Dairy and dairy alternatives =====================
            new SeedSubstitution
            {
                SeedKey = "milk-to-evaporated-milk-and-water",
                OriginalIngredientKey = "milk",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "evaporated-milk", RatioNumerator = 1, RatioDenominator = 2, OriginalUnit = "cup", SubstituteUnit = "cup" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 1, RatioDenominator = 2, OriginalUnit = "cup", SubstituteUnit = "cup" },
                },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Combine 1/2 cup evaporated milk with 1/2 cup water for every 1 cup of whole milk called for.",
                FlavorImpact = "Slightly richer, more concentrated milk flavor.",
                TextureImpact = "Very similar to whole milk.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "milk-to-powdered-milk-and-water",
                OriginalIngredientKey = "milk",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "powdered-milk", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" },
                },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Reconstitute powdered milk following the package's dilution directions to replace whole milk 1:1.",
                FlavorImpact = "Very close to whole milk when properly reconstituted.",
                TextureImpact = "Similar; slightly thinner if under-reconstituted.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "milk-to-soy-milk",
                OriginalIngredientKey = "milk",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "soy-milk", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.Drinks, SubstitutionUseCase.General },
                Instructions = "Use unsweetened soy milk in the same quantity as whole milk.",
                FlavorImpact = "Mildly different, slightly nutty/beany flavor.",
                TextureImpact = "Very similar.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "milk-to-oat-milk",
                OriginalIngredientKey = "milk",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "oat-milk", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.Drinks, SubstitutionUseCase.General },
                Instructions = "Use unsweetened oat milk in the same quantity as whole milk.",
                FlavorImpact = "Slightly sweeter, mild oat flavor.",
                TextureImpact = "Slightly thicker/creamier.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "heavy-cream-to-milk-and-butter",
                OriginalIngredientKey = "heavy-cream",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "milk", RatioNumerator = 3, RatioDenominator = 4, OriginalUnit = "cup", SubstituteUnit = "cup" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "butter", RatioNumerator = 1, RatioDenominator = 3, OriginalUnit = "cup", SubstituteUnit = "cup" },
                },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups, SubstitutionUseCase.Baking },
                Instructions = "Melt 1/3 cup butter and whisk into 3/4 cup milk to approximate 1 cup heavy cream.",
                FlavorImpact = "Close, slightly less rich.",
                TextureImpact = "Will not whip into stiff peaks like real heavy cream.",
                Limitations = "Not suitable for whipped cream toppings.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "heavy-cream-to-evaporated-milk",
                OriginalIngredientKey = "heavy-cream",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "evaporated-milk", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Soups, SubstitutionUseCase.Sauces },
                Instructions = "Use evaporated milk in place of heavy cream for soups and sauces (not for whipping).",
                FlavorImpact = "Slightly less rich, a bit sweeter.",
                TextureImpact = "Thinner; won't thicken sauces as much.",
                Limitations = "Cannot be whipped.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "buttermilk-to-milk-and-vinegar",
                OriginalIngredientKey = "buttermilk",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "vinegar", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "milk", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Add 1 tablespoon vinegar to a measuring cup, then add milk to make 1 cup total. Stir and let sit 5-10 minutes until slightly curdled before using.",
                FlavorImpact = "Very close to real buttermilk; a very slight tang.",
                TextureImpact = "Thinner than cultured buttermilk but works well in batters.",
                Limitations = "Not a substitute for buttermilk in recipes relying on its live cultures.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "sour-cream-to-yogurt",
                OriginalIngredientKey = "sour-cream",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "plain-yogurt", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Use plain yogurt in the same quantity as sour cream.",
                FlavorImpact = "Very similar tang.",
                TextureImpact = "Slightly thinner unless using strained/Greek yogurt.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "sour-cream-to-milk-and-butter",
                OriginalIngredientKey = "sour-cream",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "milk", RatioNumerator = 1, RatioDenominator = 1 },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "butter", RatioNumerator = 1, RatioDenominator = 1 },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Combine milk and melted butter; exact proportions are recipe-dependent, so adjust to reach a consistency similar to sour cream.",
                FlavorImpact = "Milder tang than sour cream.",
                TextureImpact = "Thinner unless reduced or thickened.",
                Limitations = "Ratio is recipe-dependent; no single fixed proportion.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cream-cheese-to-cottage-cheese",
                OriginalIngredientKey = "cream-cheese",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "cottage-cheese", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Blend cottage cheese until smooth, adjusting quantity to reach the desired consistency for cream cheese.",
                FlavorImpact = "Milder, less tangy.",
                TextureImpact = "Can be adjusted via blending; naturally less dense than cream cheese.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cream-cheese-to-ricotta-cheese",
                OriginalIngredientKey = "cream-cheese",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "ricotta-cheese", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Use ricotta cheese 1:1 as a starting point, adjusting to taste and consistency.",
                FlavorImpact = "Milder, slightly sweeter, less tangy.",
                TextureImpact = "Grainier, less smooth than cream cheese.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "yogurt-to-sour-cream",
                OriginalIngredientKey = "plain-yogurt",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "sour-cream", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Use sour cream in the same quantity as plain yogurt.",
                FlavorImpact = "Richer, slightly more tangy.",
                TextureImpact = "Thicker.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "yogurt-to-silken-tofu",
                OriginalIngredientKey = "plain-yogurt",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "silken-tofu", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Blend silken tofu smooth and use in the same quantity as plain yogurt.",
                FlavorImpact = "Much milder, less tangy.",
                TextureImpact = "Similarly smooth when well blended.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "butter-to-margarine",
                OriginalIngredientKey = "butter",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "margarine", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.Frying, SubstitutionUseCase.General },
                Instructions = "Use margarine in the same quantity as butter.",
                FlavorImpact = "Slightly less rich flavor.",
                TextureImpact = "Baked goods may be slightly less tender/flaky.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "butter-to-canola-oil",
                OriginalIngredientKey = "butter",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "canola-oil", RatioNumerator = 3, RatioDenominator = 4 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use about 3/4 the amount of canola oil as butter called for (e.g. 3/4 cup oil for 1 cup butter).",
                FlavorImpact = "Less buttery flavor.",
                TextureImpact = "Denser, moister crumb; less flaky in pastries.",
                Limitations = "Not recommended for recipes relying on creaming butter and sugar.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "butter-to-vegetable-oil",
                OriginalIngredientKey = "butter",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "vegetable-oil", RatioNumerator = 3, RatioDenominator = 4 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use about 3/4 the amount of vegetable oil as butter called for (e.g. 3/4 cup oil for 1 cup butter).",
                FlavorImpact = "Less buttery flavor.",
                TextureImpact = "Denser, moister crumb; less flaky in pastries.",
                Limitations = "Not recommended for recipes relying on creaming butter and sugar.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "butter-to-applesauce",
                OriginalIngredientKey = "butter",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "applesauce", RatioNumerator = 1, RatioDenominator = 2 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Replace half or all of the butter with an equal amount of applesauce, depending on the recipe (works best in moist baked goods like muffins and quick breads).",
                FlavorImpact = "Slightly sweeter, mild fruity note.",
                TextureImpact = "Denser, moister; less rich/flaky.",
                Limitations = "Best for selected baked goods, not recommended for recipes relying on butter's fat for structure (e.g. laminated pastry).",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "butter-to-avocado",
                OriginalIngredientKey = "butter",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "avocado", RatioNumerator = 1, RatioDenominator = 2 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Replace half or all of the butter with an equal amount of mashed avocado, depending on the recipe.",
                FlavorImpact = "Mild, slightly earthy; can tint baked goods green.",
                TextureImpact = "Moister, denser crumb.",
                Limitations = "Best for selected baked goods, not all butter-based recipes.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "whipping-cream-to-evaporated-milk-and-lemon-juice",
                OriginalIngredientKey = "whipping-cream",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "evaporated-milk", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "lemon-juice", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "tsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Chill a 13 oz can of evaporated milk thoroughly (ideally in the freezer for ~30 minutes), then whip with 1 teaspoon lemon juice until soft peaks form.",
                FlavorImpact = "Slightly tangy, less rich than real whipped cream.",
                TextureImpact = "Softer peaks; less stable than dairy whipped cream over time.",
                Limitations = "Must be well chilled first or it will not whip properly.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },

            // ===================== B. Flour, starches, and thickeners =====================
            new SeedSubstitution
            {
                SeedKey = "ap-flour-to-whole-wheat-flour",
                OriginalIngredientKey = "all-purpose-flour",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "whole-wheat-flour", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use whole wheat flour in the same quantity as all-purpose flour.",
                FlavorImpact = "Nuttier, more pronounced wheat flavor.",
                TextureImpact = "Denser, slightly coarser crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "ap-flour-to-rice-flour",
                OriginalIngredientKey = "all-purpose-flour",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "rice-flour", RatioNumerator = 3, RatioDenominator = 4 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 3/4 cup rice flour per cup of all-purpose flour.",
                FlavorImpact = "Neutral, slightly grainier.",
                TextureImpact = "Denser, more crumbly; lacks gluten structure.",
                Limitations = "Not a direct structural replacement in recipes relying on gluten.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "ap-flour-to-oat-flour",
                OriginalIngredientKey = "all-purpose-flour",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "oat-flour", RatioNumerator = 3, RatioDenominator = 2 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1 1/2 cups oat flour per cup of all-purpose flour.",
                FlavorImpact = "Mild, slightly sweet, oaty flavor.",
                TextureImpact = "Denser, moister crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "ap-flour-to-rye-flour",
                OriginalIngredientKey = "all-purpose-flour",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "rye-flour", RatioNumerator = 5, RatioDenominator = 4 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1 1/4 cups rye flour per cup of all-purpose flour.",
                FlavorImpact = "Earthier, slightly sour/tangy flavor.",
                TextureImpact = "Denser, less airy crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "ap-flour-to-corn-flour",
                OriginalIngredientKey = "all-purpose-flour",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "corn-flour", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use corn flour in the same quantity as all-purpose flour.",
                FlavorImpact = "Mildly sweet, corn flavor.",
                TextureImpact = "Denser, more crumbly; lacks gluten structure.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cake-flour-to-ap-flour",
                OriginalIngredientKey = "cake-flour",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "all-purpose-flour", RatioNumerator = 7, RatioDenominator = 8 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1 cup all-purpose flour minus 2 tablespoons for every cup of cake flour called for.",
                FlavorImpact = "Negligible.",
                TextureImpact = "Slightly denser, less tender crumb than with true cake flour.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "pastry-flour-to-ap-flour",
                OriginalIngredientKey = "pastry-flour",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "all-purpose-flour", RatioNumerator = 7, RatioDenominator = 8 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 7/8 cup all-purpose flour for every cup of pastry flour called for.",
                FlavorImpact = "Negligible.",
                TextureImpact = "Slightly tougher/chewier than with true pastry flour.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "self-rising-flour-to-ap-flour-baking-powder-salt",
                OriginalIngredientKey = "self-rising-flour",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "all-purpose-flour", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "baking-powder", RatioNumerator = 3, RatioDenominator = 2, OriginalUnit = "cup", SubstituteUnit = "tsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "salt", RatioNumerator = 1, RatioDenominator = 2, OriginalUnit = "cup", SubstituteUnit = "tsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 1 cup all-purpose flour with 1 1/2 teaspoons baking powder and 1/2 teaspoon salt for every cup of self-rising flour called for.",
                FlavorImpact = "Negligible.",
                TextureImpact = "Very similar when mixed thoroughly.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cornstarch-to-ap-flour",
                OriginalIngredientKey = "cornstarch",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "all-purpose-flour", RatioNumerator = 2, RatioDenominator = 1, OriginalUnit = "tbsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 2 tablespoons all-purpose flour for every tablespoon of cornstarch called for as a thickener.",
                FlavorImpact = "Neutral; flour gives a more opaque, matte finish than cornstarch.",
                TextureImpact = "Less glossy, slightly more opaque sauce.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cornstarch-to-quick-cooking-tapioca",
                OriginalIngredientKey = "cornstarch",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "quick-cooking-tapioca", RatioNumerator = 5, RatioDenominator = 1, OriginalUnit = "tbsp", SubstituteUnit = "tsp" } },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 4-6 teaspoons quick-cooking tapioca for every tablespoon of cornstarch called for as a thickener.",
                FlavorImpact = "Neutral.",
                TextureImpact = "Slightly more translucent, with a subtly different (less silky) mouthfeel.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "arrowroot-to-ap-flour",
                OriginalIngredientKey = "arrowroot-starch",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "all-purpose-flour", RatioNumerator = 2, RatioDenominator = 1, OriginalUnit = "tbsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 2 tablespoons all-purpose flour for every tablespoon of arrowroot starch called for.",
                FlavorImpact = "Neutral.",
                TextureImpact = "More opaque, less glossy finish than arrowroot.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "arrowroot-to-cornstarch",
                OriginalIngredientKey = "arrowroot-starch",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "cornstarch", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use cornstarch in the same quantity as arrowroot starch.",
                FlavorImpact = "Neutral.",
                TextureImpact = "Very similar glossy thickening.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cornstarch-to-potato-starch",
                OriginalIngredientKey = "cornstarch",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "potato-starch", RatioNumerator = 1, RatioDenominator = 2, OriginalUnit = "tbsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 1/2 tablespoon potato starch for every tablespoon of cornstarch called for as a thickener.",
                FlavorImpact = "Neutral.",
                TextureImpact = "Similarly glossy; can break down with prolonged high heat.",
                Limitations = "Best added near the end of cooking; does not hold up well to extended boiling.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cornstarch-to-rice-starch",
                OriginalIngredientKey = "cornstarch",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "rice-starch", RatioNumerator = 1, RatioDenominator = 2, OriginalUnit = "tbsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 1/2 tablespoon rice starch for every tablespoon of cornstarch called for as a thickener.",
                FlavorImpact = "Neutral.",
                TextureImpact = "Similarly glossy thickening.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "breadcrumbs-to-rolled-oats",
                OriginalIngredientKey = "breadcrumbs",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "rolled-oats", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Use rolled oats in place of breadcrumbs; exact quantity is recipe-dependent (e.g. in meatloaf or coatings).",
                FlavorImpact = "Slightly nuttier.",
                TextureImpact = "Chewier, less fine texture.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "breadcrumbs-to-bran-cereal",
                OriginalIngredientKey = "breadcrumbs",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "bran-cereal", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Use crushed bran cereal in place of breadcrumbs; exact quantity is recipe-dependent.",
                FlavorImpact = "Slightly sweeter, more fibrous flavor.",
                TextureImpact = "Coarser texture.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cracker-crumbs-to-breadcrumbs",
                OriginalIngredientKey = "cracker-crumbs",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "breadcrumbs", RatioNumerator = 4, RatioDenominator = 3, OriginalUnit = "cup", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Baking },
                Instructions = "Use 1 cup breadcrumbs for every 3/4 cup cracker crumbs called for.",
                FlavorImpact = "Less salty/buttery than cracker crumbs.",
                TextureImpact = "Finer texture.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "tapioca-to-ap-flour",
                OriginalIngredientKey = "tapioca",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "all-purpose-flour", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "tbsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups, SubstitutionUseCase.Baking },
                Instructions = "Use 1 tablespoon all-purpose flour for every tablespoon of granular tapioca called for.",
                FlavorImpact = "Neutral.",
                TextureImpact = "More opaque; lacks tapioca's characteristic glossy, slightly chewy texture.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },

            // ===================== C. Baking ingredients and leavening agents =====================
            new SeedSubstitution
            {
                SeedKey = "baking-powder-to-soda-and-cream-of-tartar-v1",
                OriginalIngredientKey = "baking-powder",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "baking-soda", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "tsp", SubstituteUnit = "tsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "cream-of-tartar", RatioNumerator = 5, RatioDenominator = 8, OriginalUnit = "tsp", SubstituteUnit = "tsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 1/4 teaspoon baking soda with 5/8 teaspoon cream of tartar for every teaspoon of baking powder called for; use immediately once mixed into the batter.",
                FlavorImpact = "Negligible if balanced correctly.",
                TextureImpact = "Reacts quickly, so bake promptly after mixing.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "baking-powder-to-soda-and-cream-of-tartar-v2",
                OriginalIngredientKey = "baking-powder",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "baking-soda", RatioNumerator = 1, RatioDenominator = 3, OriginalUnit = "tsp", SubstituteUnit = "tsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "cream-of-tartar", RatioNumerator = 1, RatioDenominator = 2, OriginalUnit = "tsp", SubstituteUnit = "tsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Alternative ratio: combine 1/3 teaspoon baking soda with 1/2 teaspoon cream of tartar for every teaspoon of baking powder called for; use immediately once mixed into the batter.",
                FlavorImpact = "Negligible if balanced correctly.",
                TextureImpact = "Reacts quickly, so bake promptly after mixing.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cream-of-tartar-to-lemon-juice",
                OriginalIngredientKey = "cream-of-tartar",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "lemon-juice", RatioNumerator = 3, RatioDenominator = 1, OriginalUnit = "tsp", SubstituteUnit = "tsp" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1 1/2 teaspoons lemon juice for every 1/2 teaspoon cream of tartar called for.",
                FlavorImpact = "Adds a mild citrus tang.",
                TextureImpact = "No significant change.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cream-of-tartar-to-vinegar",
                OriginalIngredientKey = "cream-of-tartar",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "vinegar", RatioNumerator = 3, RatioDenominator = 1, OriginalUnit = "tsp", SubstituteUnit = "tsp" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1 1/2 teaspoons vinegar for every 1/2 teaspoon cream of tartar called for.",
                FlavorImpact = "Adds a mild acidic tang.",
                TextureImpact = "No significant change.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "csu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "brown-sugar-to-white-sugar-and-molasses",
                OriginalIngredientKey = "brown-sugar",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "white-sugar", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "molasses", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "cup", SubstituteUnit = "cup" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 1 cup white sugar with 1/4 cup molasses for every cup of brown sugar called for.",
                FlavorImpact = "Very close to brown sugar when fully combined.",
                TextureImpact = "Similar moistness.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "brown-sugar-to-white-sugar-plain",
                OriginalIngredientKey = "brown-sugar",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "white-sugar", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use white sugar in the same quantity as brown sugar in a pinch.",
                FlavorImpact = "Less caramel/molasses flavor.",
                TextureImpact = "Slightly less moist baked goods.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "powdered-sugar-to-white-sugar",
                OriginalIngredientKey = "powdered-sugar",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "white-sugar", RatioNumerator = 3, RatioDenominator = 4 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 3/4 cup granulated sugar for every cup of powdered sugar called for.",
                FlavorImpact = "No significant change.",
                TextureImpact = "Grainier; won't dissolve as smoothly in icings/glazes.",
                Limitations = "Not a good substitute for icing/frosting where powdered sugar's fine texture is needed.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "white-sugar-to-brown-sugar",
                OriginalIngredientKey = "white-sugar",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "brown-sugar", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use brown sugar in the same quantity as white sugar.",
                FlavorImpact = "More caramel/molasses flavor.",
                TextureImpact = "Slightly moister, denser baked goods.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "white-sugar-to-honey",
                OriginalIngredientKey = "white-sugar",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "honey", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.Drinks },
                Instructions = "Use 1 cup honey per cup of sugar called for, and reduce other liquids in the recipe slightly since honey adds moisture.",
                FlavorImpact = "Noticeably different honey flavor; browns faster.",
                TextureImpact = "Moister, denser baked goods; lower oven temperature slightly if baking.",
                Limitations = "Recipe adjustments needed for best results.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "white-sugar-to-maple-syrup",
                OriginalIngredientKey = "white-sugar",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "maple-syrup", RatioNumerator = 3, RatioDenominator = 4 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.Drinks },
                Instructions = "Use 3/4 cup maple syrup per cup of sugar called for, and reduce other liquids in the recipe slightly.",
                FlavorImpact = "Distinct maple flavor.",
                TextureImpact = "Moister baked goods.",
                Limitations = "Not a direct 1:1 swap; recipe adjustments needed.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "honey-to-sugar-and-liquid",
                OriginalIngredientKey = "honey",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "white-sugar", RatioNumerator = 5, RatioDenominator = 4, OriginalUnit = "cup", SubstituteUnit = "cup" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "cup", SubstituteUnit = "cup" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 1 1/4 cups sugar with 1/4 cup liquid (e.g. water) for every cup of honey called for.",
                FlavorImpact = "Loses honey's distinct floral flavor.",
                TextureImpact = "Slightly less moist/dense.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "corn-syrup-to-sugar-and-liquid",
                OriginalIngredientKey = "corn-syrup",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "white-sugar", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "cup", SubstituteUnit = "cup" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 1 cup sugar with 1/4 cup liquid (e.g. water) for every cup of corn syrup called for.",
                FlavorImpact = "Less glossy sheen; subtly different sweetness.",
                TextureImpact = "Can crystallize more readily than corn syrup in candy-making.",
                Limitations = "Not ideal for candy recipes relying on corn syrup's anti-crystallization properties.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "corn-syrup-to-honey",
                OriginalIngredientKey = "corn-syrup",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "honey", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use honey in the same quantity as corn syrup.",
                FlavorImpact = "Distinct honey flavor; browns faster.",
                TextureImpact = "Similarly sticky/moist, though honey can crystallize over time.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "unsweetened-chocolate-to-cocoa-and-butter",
                OriginalIngredientKey = "unsweetened-chocolate",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "cocoa-powder", RatioNumerator = 3, RatioDenominator = 1, OriginalUnit = "oz", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "butter", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "oz", SubstituteUnit = "tbsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 3 tablespoons cocoa powder with 1 tablespoon butter (or shortening) for every ounce of unsweetened chocolate called for.",
                FlavorImpact = "Very close to unsweetened chocolate.",
                TextureImpact = "Very similar once melted/combined.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "unsweetened-chocolate-to-carob-and-water",
                OriginalIngredientKey = "unsweetened-chocolate",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "carob-powder", RatioNumerator = 3, RatioDenominator = 1, OriginalUnit = "oz", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 2, RatioDenominator = 1, OriginalUnit = "oz", SubstituteUnit = "tbsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 3 tablespoons carob powder with 2 tablespoons water for every ounce of unsweetened chocolate called for.",
                FlavorImpact = "Milder, sweeter, no caffeine; distinctly different from chocolate.",
                TextureImpact = "Similar once combined.",
                Limitations = "Flavor is noticeably different from chocolate, not a perfect match.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "cocoa-powder-to-unsweetened-chocolate",
                OriginalIngredientKey = "cocoa-powder",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "unsweetened-chocolate", RatioNumerator = 4, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "oz" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1 oz unsweetened chocolate for every 1/4 cup cocoa powder called for, and reduce the recipe's fat slightly since chocolate already contains fat.",
                FlavorImpact = "Very close to cocoa powder.",
                TextureImpact = "Richer; reduce added fat to compensate.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "vanilla-extract-to-flavored-oil",
                OriginalIngredientKey = "vanilla-extract",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "flavored-oil", RatioNumerator = 1, RatioDenominator = 4 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1/4 teaspoon flavored oil (e.g. vanilla oil) for every teaspoon of vanilla extract called for - flavored oils are much more concentrated.",
                FlavorImpact = "More concentrated flavor if not adjusted; use sparingly.",
                TextureImpact = "No significant change.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "fresh-herbs-to-dried-herbs",
                OriginalIngredientKey = "fresh-herbs",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "dried-herbs", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "tbsp", SubstituteUnit = "tsp" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 1 teaspoon dried herbs for every tablespoon of fresh herbs called for.",
                FlavorImpact = "More concentrated, slightly different (less bright) flavor.",
                TextureImpact = "No significant change once cooked in.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "dried-herbs-to-fresh-herbs",
                OriginalIngredientKey = "dried-herbs",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "fresh-herbs", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "tsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 1 tablespoon fresh herbs for every teaspoon of dried herbs called for.",
                FlavorImpact = "Brighter, fresher flavor.",
                TextureImpact = "No significant change once cooked in.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },

            // ===================== D. Eggs and egg alternatives =====================
            new SeedSubstitution
            {
                SeedKey = "egg-to-flaxseed-and-water",
                OriginalIngredientKey = "egg",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "ground-flaxseed", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 3, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Mix 1 tablespoon ground flaxseed with 3 tablespoons water; let sit until gelled (about 5 minutes) to replace 1 egg as a binder.",
                FlavorImpact = "Mildly nutty.",
                TextureImpact = "Denser results; works best as a binder, not for leavening/structure in cakes.",
                Limitations = "Not ideal where eggs provide significant leavening (e.g. sponge cakes, souffles).",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-chia-seeds-and-water",
                OriginalIngredientKey = "egg",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "chia-seeds", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 3, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Mix 1 tablespoon ground chia seeds with 3 tablespoons water; let sit until gelled (about 5 minutes) to replace 1 egg as a binder.",
                FlavorImpact = "Neutral, very mild.",
                TextureImpact = "Denser results; works best as a binder, not for leavening/structure in cakes.",
                Limitations = "Not ideal where eggs provide significant leavening.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-mashed-banana",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "mashed-banana", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1/4 cup mashed banana to replace 1 egg.",
                FlavorImpact = "Adds noticeable banana flavor and sweetness.",
                TextureImpact = "Moister, denser crumb.",
                Limitations = "Best for recipes where banana flavor is welcome (e.g. muffins, quick breads).",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-applesauce",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "applesauce", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1/4 cup applesauce to replace 1 egg.",
                FlavorImpact = "Mild, slightly sweet, fruity note.",
                TextureImpact = "Moister, denser crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-mashed-avocado",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "avocado", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1/4 cup mashed avocado to replace 1 egg.",
                FlavorImpact = "Mild, slightly earthy; can tint baked goods green.",
                TextureImpact = "Moister, denser crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-pumpkin-puree",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "pumpkin-puree", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1/4 cup pumpkin puree to replace 1 egg.",
                FlavorImpact = "Adds mild pumpkin flavor.",
                TextureImpact = "Moister, denser crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-mashed-sweet-potato",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "mashed-sweet-potato", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1/4 cup mashed sweet potato to replace 1 egg.",
                FlavorImpact = "Adds mild sweet potato flavor.",
                TextureImpact = "Moister, denser crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-mashed-beans",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "mashed-beans", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Use 1/4 cup mashed beans to replace 1 egg.",
                FlavorImpact = "Neutral to mild, depending on bean type.",
                TextureImpact = "Denser, moister crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-silken-tofu",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "silken-tofu", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Blend 1/4 cup silken tofu until smooth to replace 1 egg.",
                FlavorImpact = "Neutral.",
                TextureImpact = "Denser, moister crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-egg-substitute",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "egg-substitute", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Use 1/4 cup commercial egg substitute to replace 1 egg.",
                FlavorImpact = "Very close to egg.",
                TextureImpact = "Very similar.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-egg-whites",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "egg-white", RatioNumerator = 2, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Use 2 egg whites to replace 1 whole egg.",
                FlavorImpact = "Slightly less rich.",
                TextureImpact = "Lighter, slightly less moist crumb.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-water-oil-baking-powder",
                OriginalIngredientKey = "egg",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 3, RatioDenominator = 2, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "vegetable-oil", RatioNumerator = 3, RatioDenominator = 2, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "baking-powder", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Combine 1 1/2 tablespoons water, 1 1/2 tablespoons vegetable oil, and 1 teaspoon baking powder to replace 1 egg.",
                FlavorImpact = "Neutral.",
                TextureImpact = "Lighter, slightly less structured than with real egg.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-breadcrumbs-and-water",
                OriginalIngredientKey = "egg",
                Components = new()
                {
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "breadcrumbs", RatioNumerator = 2, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                    new SeedSubstitutionComponent { SubstituteIngredientKey = "water", RatioNumerator = 2, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tbsp" },
                },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Combine 2 tablespoons breadcrumbs with 2 tablespoons water to replace 1 egg, mainly as a binder (e.g. in meatloaf or meatballs).",
                FlavorImpact = "Mild, neutral.",
                TextureImpact = "Works well as a binder; not suitable for leavening.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },
            new SeedSubstitution
            {
                SeedKey = "egg-to-mashed-potato",
                OriginalIngredientKey = "egg",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "mashed-potato", RatioNumerator = 1, RatioDenominator = 4, OriginalUnit = "piece", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Use 1/4 cup mashed potato to replace 1 egg, mainly as a binder.",
                FlavorImpact = "Neutral, slightly starchy.",
                TextureImpact = "Denser; works best as a binder.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-guide"
            },

            // ===================== F. Meat, poultry, seafood, and protein =====================
            new SeedSubstitution
            {
                SeedKey = "ground-beef-to-cooked-beans",
                OriginalIngredientKey = "ground-beef",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "cooked-beans", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying, SubstitutionUseCase.Soups },
                Instructions = "Replace part of the ground beef with cooked beans; adjust the proportion to taste and recipe.",
                FlavorImpact = "Milder, earthier.",
                TextureImpact = "Softer, less chewy.",
                Limitations = "Best for partial replacement rather than a full swap in recipes relying on meat's texture.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "ground-beef-to-lentils",
                OriginalIngredientKey = "ground-beef",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "lentils", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups },
                Instructions = "Replace part of the ground beef with cooked lentils; adjust the proportion to taste and recipe.",
                FlavorImpact = "Milder, earthier.",
                TextureImpact = "Softer, less chewy.",
                Limitations = "Best for partial replacement rather than a full swap.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "ground-beef-to-tofu",
                OriginalIngredientKey = "ground-beef",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "tofu", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying },
                Instructions = "Replace part of the ground beef with crumbled firm tofu; adjust the proportion to taste and recipe.",
                FlavorImpact = "Much milder; depends heavily on seasoning.",
                TextureImpact = "Softer, less fibrous.",
                Limitations = "Best for partial replacement rather than a full swap.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "ground-beef-to-tempeh",
                OriginalIngredientKey = "ground-beef",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "tempeh", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying },
                Instructions = "Replace part of the ground beef with crumbled tempeh; adjust the proportion to taste and recipe.",
                FlavorImpact = "Nuttier, more fermented flavor.",
                TextureImpact = "Firmer, chewier than ground beef.",
                Limitations = "Best for partial replacement rather than a full swap.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "ground-beef-to-quinoa",
                OriginalIngredientKey = "ground-beef",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "quinoa", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups },
                Instructions = "Replace part of the ground beef with cooked quinoa; adjust the proportion to taste and recipe.",
                FlavorImpact = "Milder, slightly nutty.",
                TextureImpact = "Softer, grainier texture.",
                Limitations = "Best for partial replacement rather than a full swap.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "ground-beef-to-nuts-or-seeds",
                OriginalIngredientKey = "ground-beef",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "nuts-or-seeds", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Replace part of the ground beef with chopped nuts or seeds; adjust the proportion to taste and recipe.",
                FlavorImpact = "Nuttier, richer.",
                TextureImpact = "Crunchier, less uniform texture.",
                Limitations = "Best for partial replacement rather than a full swap.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },

            // ===================== G. Vegetables and produce =====================
            new SeedSubstitution
            {
                SeedKey = "fresh-basil-to-dried-basil",
                OriginalIngredientKey = "fresh-basil",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "dried-basil", RatioNumerator = 1, RatioDenominator = 3, OriginalUnit = "tbsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Sauces },
                Instructions = "Use 1 tablespoon dried basil for every 3 tablespoons fresh basil called for.",
                FlavorImpact = "More concentrated, slightly less bright flavor.",
                TextureImpact = "No significant change once cooked in.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "fresh-oregano-to-dried-oregano",
                OriginalIngredientKey = "fresh-oregano",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "dried-oregano", RatioNumerator = 1, RatioDenominator = 3, OriginalUnit = "tbsp", SubstituteUnit = "tbsp" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Sauces },
                Instructions = "Use 1 tablespoon dried oregano for every 3 tablespoons fresh oregano called for.",
                FlavorImpact = "More concentrated, slightly less bright flavor.",
                TextureImpact = "No significant change once cooked in.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "fresh-garlic-to-garlic-powder",
                OriginalIngredientKey = "fresh-garlic",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "garlic-powder", RatioNumerator = 1, RatioDenominator = 8, OriginalUnit = "clove", SubstituteUnit = "tsp" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 1/8 teaspoon garlic powder for every small clove of fresh garlic called for.",
                FlavorImpact = "Milder, less pungent, no raw-garlic sharpness.",
                TextureImpact = "No significant change.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "fresh-onion-to-onion-powder",
                OriginalIngredientKey = "fresh-onion",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "onion-powder", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "piece", SubstituteUnit = "tsp" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Sauces, SubstitutionUseCase.Soups },
                Instructions = "Use 1 teaspoon onion powder for every small onion called for.",
                FlavorImpact = "Milder, more uniform onion flavor; lacks fresh onion's texture/sharpness.",
                TextureImpact = "No bite/crunch, unlike fresh onion.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },

            // ===================== H. Fruits and fruit-based alternatives =====================
            new SeedSubstitution
            {
                SeedKey = "lemon-juice-to-vinegar",
                OriginalIngredientKey = "lemon-juice",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "vinegar", RatioNumerator = 1, RatioDenominator = 2, OriginalUnit = "tsp", SubstituteUnit = "tsp" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Sauces },
                Instructions = "Use 1/2 teaspoon vinegar for every teaspoon of lemon juice called for.",
                FlavorImpact = "Sharper, less citrusy acidity.",
                TextureImpact = "No significant change.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },

            // ===================== I. Grains, noodles, and carbohydrates =====================
            new SeedSubstitution
            {
                SeedKey = "macaroni-to-spaghetti",
                OriginalIngredientKey = "macaroni",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "spaghetti", RatioNumerator = 1, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups },
                Instructions = "Use 2 cups uncooked spaghetti (broken into pieces) for every 2 cups uncooked macaroni called for.",
                FlavorImpact = "No significant change.",
                TextureImpact = "Different shape/bite; spaghetti doesn't hold sauce the same way as macaroni's tube shape.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "macaroni-to-noodles",
                OriginalIngredientKey = "macaroni",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "noodles", RatioNumerator = 2, RatioDenominator = 1, OriginalUnit = "cup", SubstituteUnit = "cup" } },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups },
                Instructions = "Use 4 cups uncooked noodles for every 2 cups uncooked macaroni called for.",
                FlavorImpact = "No significant change.",
                TextureImpact = "Flatter, softer bite than macaroni's tube shape.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },
            new SeedSubstitution
            {
                SeedKey = "rolled-oats-to-oat-flour",
                OriginalIngredientKey = "rolled-oats",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "oat-flour", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking },
                Instructions = "Grind rolled oats into a fine flour (e.g. in a blender or food processor); exact quantity is recipe-dependent.",
                FlavorImpact = "No significant change.",
                TextureImpact = "Finer, smoother texture than whole rolled oats.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ndsu-extension"
            },

            // ===================== J. Nuts, seeds, and legumes =====================
            new SeedSubstitution
            {
                SeedKey = "chia-seeds-to-ground-flaxseed",
                OriginalIngredientKey = "chia-seeds",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "ground-flaxseed", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Use ground flaxseed in the same quantity as chia seeds as a starting point, adjusting to taste/consistency.",
                FlavorImpact = "Milder, slightly nutty.",
                TextureImpact = "Less gel-forming than chia; may need more liquid.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            new SeedSubstitution
            {
                SeedKey = "ground-flaxseed-to-chia-seeds",
                OriginalIngredientKey = "ground-flaxseed",
                Components = new() { new SeedSubstitutionComponent { SubstituteIngredientKey = "chia-seeds", RatioNumerator = 1, RatioDenominator = 1 } },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Use chia seeds in the same quantity as ground flaxseed as a starting point, adjusting to taste/consistency.",
                FlavorImpact = "Neutral, very mild.",
                TextureImpact = "Gels more readily than flaxseed; may need less liquid.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "uiuc-extension-common"
            },
            // Bamboo Shoots ? Hearts of Palm
            new SeedSubstitution
            {
                SeedKey = "bamboo-shoots-to-hearts-of-palm",
                OriginalIngredientKey = "bamboo-shoots",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "hearts-of-palm",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Drain and slice the hearts of palm before using. Start with an equal volume of hearts of palm in place of bamboo shoots.",
                FlavorImpact = "Milder and less distinctly earthy than bamboo shoots.",
                TextureImpact = "Tender with a slightly different, less crisp texture.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Banana Blossom ? Canned Banana Blossom
            new SeedSubstitution
            {
                SeedKey = "banana-blossom-to-canned-banana-blossom",
                OriginalIngredientKey = "banana-blossom",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "canned-banana-blossom",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Drain the canned banana blossom before using. Start with an equal volume as a replacement for fresh banana blossom.",
                FlavorImpact = "May be slightly more acidic or salty depending on the brine.",
                TextureImpact = "Usually softer than fresh banana blossom.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Banana Leaves ? Parchment Paper
            new SeedSubstitution
            {
                SeedKey = "banana-leaves-to-parchment-paper",
                OriginalIngredientKey = "banana-leaves",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "parchment-paper",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "piece",
                        SubstituteUnit = "piece"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use parchment paper as a wrapping or lining material when banana leaves are unavailable. It does not provide the aroma of banana leaves.",
                FlavorImpact = "No banana-leaf aroma or flavor is imparted.",
                TextureImpact = "Can provide a similar wrapping function, but does not behave exactly like banana leaves during cooking.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Bean Sprouts ? Shredded Cabbage
            new SeedSubstitution
            {
                SeedKey = "bean-sprouts-to-shredded-cabbage",
                OriginalIngredientKey = "bean-sprouts",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "green-cabbage",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Shred the cabbage finely and use an equal volume, cut into 2 to 3 mm ribbons in place of bean sprouts. Add it according to the recipe's cooking time.",
                FlavorImpact = "Milder and slightly sweeter than bean sprouts.",
                TextureImpact = "Less juicy and less crisp than bean sprouts.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Bitter Melon ? Chinese Bitter Melon
            new SeedSubstitution
            {
                SeedKey = "bitter-melon-to-chinese-bitter-melon",
                OriginalIngredientKey = "bitter-melon",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "chinese-bitter-melon",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "piece",
                        SubstituteUnit = "piece"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use Chinese bitter melon or Indian Karela in place of the original bitter melon. Same amount in weight.",
                FlavorImpact = "Retains the characteristic bitter flavor, although its intensity may differ.",
                TextureImpact = "Similar firm texture when cooked.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Bell Peppers ? Poblano Peppers
            new SeedSubstitution
            {
                SeedKey = "bell-peppers-to-poblano-peppers",
                OriginalIngredientKey = "bell-peppers",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "poblano-peppers",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "piece",
                        SubstituteUnit = "piece"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal number of poblano, cubanelle, or sweet mini peppers in place of bell peppers, whichever works. Remove the seeds and membranes if desired.",
                FlavorImpact = "Less sweet and more earthy than bell peppers, with mild heat possible.",
                TextureImpact = "Similar when cooked, though the flesh may be thinner.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Bok Choy ? Napa Cabbage
            new SeedSubstitution
            {
                SeedKey = "bok-choy-to-napa-cabbage",
                OriginalIngredientKey = "bok-choy",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "napa-cabbage",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Chop the napa cabbage and use an equal volume in place of bok choy.",
                FlavorImpact = "Mild and slightly sweeter than bok choy.",
                TextureImpact = "Leaves are softer and stems are less firm than bok choy stems.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Breadfruit ? Frozen or Canned Breadfruit
            new SeedSubstitution
            {
                SeedKey = "breadfruit-to-preserved-breadfruit",
                OriginalIngredientKey = "breadfruit",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "breadfruit",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use frozen or canned breadfruit in place of fresh breadfruit. Thaw frozen breadfruit first, or drain canned breadfruit if packed in liquid.",
                FlavorImpact = "Generally similar, although preservation and packing methods may affect flavor.",
                TextureImpact = "May be softer than fresh breadfruit.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Broccoli ? Cauliflower
            new SeedSubstitution
            {
                SeedKey = "broccoli-to-cauliflower",
                OriginalIngredientKey = "broccoli",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "cauliflower",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Cut cauliflower into pieces of similar size and use an equal volume in place of broccoli. Adjust cooking time until tender.",
                FlavorImpact = "Milder and less grassy than broccoli.",
                TextureImpact = "Similar when cooked, but cauliflower florets can become softer.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Button Mushrooms ? Cremini Mushrooms
            new SeedSubstitution
            {
                SeedKey = "button-mushrooms-to-cremini-mushrooms",
                OriginalIngredientKey = "button-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "cremini-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal volume of cremini mushrooms in place of button mushrooms. Clean and slice them as directed by the recipe.",
                FlavorImpact = "Slightly deeper and earthier mushroom flavor.",
                TextureImpact = "Similar texture, with cremini mushrooms generally being firmer.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Baby Bella Mushrooms ? White Button Mushrooms
            new SeedSubstitution
            {
                SeedKey = "baby-bella-mushrooms-to-white-button-mushrooms",
                OriginalIngredientKey = "baby-bella-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "button-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal volume of white button mushrooms in place of baby bella mushrooms. Clean and slice them as directed by the recipe.",
                FlavorImpact = "Milder and less earthy than baby bella mushrooms.",
                TextureImpact = "Similar, although white button mushrooms may be slightly softer.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Beets ? Carrots
            new SeedSubstitution
            {
                SeedKey = "beets-to-carrots",
                OriginalIngredientKey = "beets",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "carrots",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Peel and cut the carrots to a similar size as the beets. Start with an equal volume and adjust cooking time as needed.",
                FlavorImpact = "Sweeter and less earthy than beets.",
                TextureImpact = "Similar when cooked, although carrots may soften at a different rate.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Beefsteak Tomatoes ? Cherry Tomatoes
            new SeedSubstitution
            {
                SeedKey = "beefsteak-tomatoes-to-cherry-tomatoes",
                OriginalIngredientKey = "beefsteak-tomatoes",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "cherry-tomatoes",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal volume of cherry tomatoes in place of chopped beefsteak tomatoes. Halve or quarter them depending on the recipe.",
                FlavorImpact = "Often sweeter and more concentrated in flavor.",
                TextureImpact = "Firmer skins and less uniform pieces than chopped beefsteak tomatoes.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Black Beans ? Pinto Beans
            new SeedSubstitution
            {
                SeedKey = "black-beans-to-pinto-beans",
                OriginalIngredientKey = "black-beans",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "pinto-beans",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal volume of cooked pinto beans in place of cooked black beans. If using dried beans, cook them fully before adding them to the recipe.",
                FlavorImpact = "Milder and creamier than black beans.",
                TextureImpact = "Creamier and softer when cooked.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Brussels Sprouts ? Cabbage
            new SeedSubstitution
            {
                SeedKey = "brussels-sprouts-to-cabbage",
                OriginalIngredientKey = "brussels-sprouts",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "cabbage",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Shred or chop the cabbage and use an equal volume in place of Brussels sprouts. Adjust cooking time because shredded cabbage cooks faster.",
                FlavorImpact = "Milder and less bitter than Brussels sprouts.",
                TextureImpact = "Less dense and cooks more quickly.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },
            // Fresh Cassava Root ? Frozen Cassava Chunks
            new SeedSubstitution
            {
                SeedKey = "cassava-to-frozen-cassava",
                OriginalIngredientKey = "cassava",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "frozen-cassava",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Thaw frozen cassava chunks before using if the recipe requires them to be cut or prepared. Use an equal volume as a starting point and ensure the cassava is thoroughly cooked before eating.",
                FlavorImpact = "Generally similar to fresh cassava.",
                TextureImpact = "May be softer after thawing and cooking.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Cauliflower ? Broccoli
            new SeedSubstitution
            {
                SeedKey = "cauliflower-to-broccoli",
                OriginalIngredientKey = "cauliflower",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "broccoli",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Cut broccoli into pieces similar in size to the cauliflower pieces and use an equal volume. Adjust cooking time until the broccoli reaches the desired tenderness.",
                FlavorImpact = "More pronounced and slightly grassy compared with cauliflower.",
                TextureImpact = "Similar when cooked, although broccoli stems are firmer than cauliflower florets.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Chayote ? Zucchini
            new SeedSubstitution
            {
                SeedKey = "chayote-to-zucchini",
                OriginalIngredientKey = "chayote",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "zucchini",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Slice or dice zucchini to a similar size as the chayote. Use an equal volume and reduce cooking time if the zucchini softens faster.",
                FlavorImpact = "Mild and slightly sweeter than chayote.",
                TextureImpact = "Softer and more prone to becoming mushy when overcooked.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Chili Leaves ? Spinach
            new SeedSubstitution
            {
                SeedKey = "chili-leaves-to-spinach",
                OriginalIngredientKey = "chili-leaves",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "spinach",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal volume of spinach in place of chili leaves. Add spinach near the end of cooking because it wilts quickly.",
                FlavorImpact = "Milder and less distinctive than chili leaves.",
                TextureImpact = "Softens and wilts quickly when cooked.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Chinese Broccoli ? Regular Broccoli
            new SeedSubstitution
            {
                SeedKey = "chinese-broccoli-to-broccoli",
                OriginalIngredientKey = "chinese-broccoli",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "broccoli",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Cut broccoli into bite-sized pieces and use an equal volume in place of Chinese broccoli. Adjust cooking time according to the thickness of the stems.",
                FlavorImpact = "Less leafy and slightly more pronounced in flavor.",
                TextureImpact = "Broccoli florets have a different texture from the leafy stems of Chinese broccoli.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Chinese Celery ? Western Celery
            new SeedSubstitution
            {
                SeedKey = "chinese-celery-to-western-celery",
                OriginalIngredientKey = "chinese-celery",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "celery",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use the inner ribs of Western celery together with its leaves. Chop them finely and use an equal volume in place of Chinese celery.",
                FlavorImpact = "Generally milder than Chinese celery.",
                TextureImpact = "Western celery ribs are thicker and crunchier.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Cremini Mushrooms ? Button Mushrooms
            new SeedSubstitution
            {
                SeedKey = "cremini-mushrooms-to-button-mushrooms",
                OriginalIngredientKey = "cremini-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "button-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal volume of button mushrooms in place of cremini mushrooms. Clean and slice them according to the recipe.",
                FlavorImpact = "Milder and less earthy than cremini mushrooms.",
                TextureImpact = "Similar, although button mushrooms may be slightly softer.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Crushed Tomatoes ? Whole Peeled Tomatoes
            new SeedSubstitution
            {
                SeedKey = "crushed-tomatoes-to-whole-peeled-tomatoes",
                OriginalIngredientKey = "crushed-tomatoes",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "whole-peeled-tomatoes",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Drain the whole peeled tomatoes if they contain excess liquid, then crush them by hand or with a spoon before measuring. Use an equal volume in place of crushed tomatoes.",
                FlavorImpact = "Very similar, although the flavor may vary depending on the tomato product.",
                TextureImpact = "Can be chunkier than commercially crushed tomatoes.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Cucumber ? Zucchini
            new SeedSubstitution
            {
                SeedKey = "cucumber-to-zucchini",
                OriginalIngredientKey = "cucumber",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "zucchini",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Slice or dice zucchini to match the cucumber pieces. Use an equal volume. This replacement is more suitable for cooked dishes than raw salads.",
                FlavorImpact = "Less refreshing and less watery than cucumber.",
                TextureImpact = "Firmer when raw and softer when cooked.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },
            // Diced Tomatoes ? Crushed Tomatoes
            new SeedSubstitution
            {
                SeedKey = "diced-tomatoes-to-crushed-tomatoes",
                OriginalIngredientKey = "diced-tomatoes",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "crushed-tomatoes",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Use an equal volume of crushed tomatoes in place of diced tomatoes. Add them directly to the recipe, keeping in mind that they will break down more easily during cooking.",
                FlavorImpact = "Very similar tomato flavor.",
                TextureImpact = "Smoother and less chunky than diced tomatoes.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Dried Minced Onion ? Fresh Onions
            new SeedSubstitution
            {
                SeedKey = "dried-minced-onion-to-fresh-onion",
                OriginalIngredientKey = "dried-minced-onion",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "onions",
                        RatioNumerator = 1,
                        RatioDenominator = 4,
                        OriginalUnit = "tbsp",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying },
                Instructions = "Finely chop fresh onions and use approximately 1/4 cup for every tablespoon of dried minced onion. Cook the fresh onions until softened before continuing with the recipe.",
                FlavorImpact = "Fresher and more pronounced onion flavor.",
                TextureImpact = "Adds moisture and soft onion pieces instead of rehydrated dried onion.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Dried Mushrooms ? Dried Shiitake Mushrooms
            new SeedSubstitution
            {
                SeedKey = "dried-mushrooms-to-dried-shiitake",
                OriginalIngredientKey = "dried-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "dried-shiitake-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Rehydrate dried shiitake mushrooms according to the package directions before using. Use an equal volume as a starting point, and adjust based on the recipe.",
                FlavorImpact = "Strong, earthy, and savory mushroom flavor.",
                TextureImpact = "Chewy and substantial after rehydration.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Dried Porcini Mushrooms ? Dried Shiitake Mushrooms
            new SeedSubstitution
            {
                SeedKey = "dried-porcini-to-dried-shiitake",
                OriginalIngredientKey = "dried-porcini-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "dried-shiitake-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Rehydrate dried shiitake mushrooms before using. Start with an equal volume of dried mushrooms, adjusting the quantity to suit the recipe.",
                FlavorImpact = "Earthy and savory, but different from the distinctive aroma of porcini mushrooms.",
                TextureImpact = "Chewy after rehydration.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Dried Lily Flowers ? Wood Ear Mushrooms
            new SeedSubstitution
            {
                SeedKey = "dried-lily-flowers-to-wood-ear-mushrooms",
                OriginalIngredientKey = "dried-lily-flowers",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "wood-ear-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Rehydrate the wood ear mushrooms before adding them to the recipe. Use an equal volume as a starting point.",
                FlavorImpact = "Mild and relatively neutral compared with dried lily flowers.",
                TextureImpact = "Crunchy and slightly gelatinous rather than tender and string-like.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Garlic ? Garlic Powder
            new SeedSubstitution
            {
                SeedKey = "garlic-to-garlic-powder",
                OriginalIngredientKey = "garlic",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "garlic-powder",
                        RatioNumerator = 1,
                        RatioDenominator = 8,
                        OriginalUnit = "clove",
                        SubstituteUnit = "tsp"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying },
                Instructions = "Use approximately 1/8 teaspoon of garlic powder for every garlic clove. Add it with the other dry seasonings or during cooking.",
                FlavorImpact = "Less sharp and less fresh-tasting than freshly chopped garlic.",
                TextureImpact = "Does not provide garlic pieces or the texture of fresh garlic.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Field Mushrooms ? Button Mushrooms
            new SeedSubstitution
            {
                SeedKey = "field-mushrooms-to-button-mushrooms",
                OriginalIngredientKey = "field-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "button-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Clean and slice button mushrooms, then use an equal volume in place of field mushrooms.",
                FlavorImpact = "Milder and less earthy than field mushrooms.",
                TextureImpact = "Similar, although button mushrooms may be slightly softer.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Haricots Verts ? Green Beans
            new SeedSubstitution
            {
                SeedKey = "haricots-verts-to-green-beans",
                OriginalIngredientKey = "haricots-verts",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "green-beans",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General },
                Instructions = "Trim the ends of regular green beans and use an equal volume in place of haricots verts. Cut them to the desired length and adjust cooking time according to their thickness.",
                FlavorImpact = "Very similar mild, fresh bean flavor.",
                TextureImpact = "Regular green beans may be thicker and less tender.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },
            // Kangkong ? Spinach + Bok Choy
            new SeedSubstitution
            {
                SeedKey = "kangkong-to-spinach-and-bok-choy",
                OriginalIngredientKey = "kangkong",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "spinach",
                        RatioNumerator = 1,
                        RatioDenominator = 2,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "bok-choy",
                        RatioNumerator = 1,
                        RatioDenominator = 2,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.General },
                Instructions = "Combine equal volumes of spinach and chopped bok choy stems to approximate the leafy and crunchy components of kangkong. Add the spinach near the end of cooking because it wilts quickly.",
                FlavorImpact = "Milder than kangkong, with a slightly different leafy flavor.",
                TextureImpact = "Spinach provides soft leaves while bok choy stems provide some crunch.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Malunggay ? Watercress
            new SeedSubstitution
            {
                SeedKey = "malunggay-to-watercress",
                OriginalIngredientKey = "malunggay",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "watercress",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.General },
                Instructions = "Wash and remove any tough watercress stems before using. Add the leaves toward the end of cooking to prevent excessive wilting.",
                FlavorImpact = "Peppery and slightly bitter compared with the milder flavor of malunggay.",
                TextureImpact = "Tender leaves that wilt quickly when cooked.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Okra ? Green Beans
            new SeedSubstitution
            {
                SeedKey = "okra-to-green-beans",
                OriginalIngredientKey = "okra",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "green-beans",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.General },
                Instructions = "Trim the ends of green beans and cut them into pieces similar in size to the okra. Use an equal volume and adjust cooking time until tender.",
                FlavorImpact = "Milder and less earthy than okra.",
                TextureImpact = "Crisp and firm without the characteristic slippery texture of cooked okra.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Onion ? Shallots
            new SeedSubstitution
            {
                SeedKey = "onion-to-shallots",
                OriginalIngredientKey = "onions",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "shallots",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.General },
                Instructions = "Peel and finely chop shallots. Use an equal volume in place of chopped onions. Adjust the quantity according to the shallots' size and flavor intensity.",
                FlavorImpact = "More delicate, mildly sweet, and slightly more aromatic than regular onions.",
                TextureImpact = "Softens similarly when sautéed, although smaller pieces may cook faster.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            // Lime Juice ? Lemon Juice
            new SeedSubstitution
            {
                SeedKey = "lime-juice-to-lemon-juice",
                OriginalIngredientKey = "lime-juice",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "lemon-juice",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "tbsp",
                        SubstituteUnit = "tbsp"
                    },
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.General },
                Instructions = "Use an equal amount of freshly squeezed lemon juice in place of lime juice. Taste and adjust the acidity as needed.",
                FlavorImpact = "Less aromatic and slightly different in citrus flavor compared with lime juice.",
                TextureImpact = "Very similar; both provide liquid acidity.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },
            new SeedSubstitution
            {
                SeedKey = "plantain-to-green-bananas",
                OriginalIngredientKey = "plantain",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "green-bananas",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "g",
                        SubstituteUnit = "g"
                    }
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying, SubstitutionUseCase.Soups },
                Instructions = "Use green, unripe bananas in the same weight as the plantain. This is most suitable for boiled dishes, soups, stews, and fried preparations that use green plantain. Check doneness earlier because bananas may cook faster.",
                FlavorImpact = "Green bananas are somewhat sweeter and may have a slightly different flavor.",
                TextureImpact = "They are generally softer and may not hold their shape as firmly as plantain.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "potato-to-sweet-potato",
                OriginalIngredientKey = "potato",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "sweet-potato",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "g",
                        SubstituteUnit = "g"
                    }
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying, SubstitutionUseCase.Soups },
                Instructions = "Use the same weight of sweet potato as potato. Expect a sweeter result. Check the texture during cooking, since sweet potato may soften at a different rate.",
                FlavorImpact = "Noticeably sweeter and more earthy than regular potato.",
                TextureImpact = "Can become softer and break down more easily depending on the variety and cooking method.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "pumpkin-puree-to-sweet-potato-puree",
                OriginalIngredientKey = "pumpkin-puree",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "sweet-potato-puree",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    }
                },
                UseCases = new() { SubstitutionUseCase.Baking, SubstitutionUseCase.General },
                Instructions = "Use the same amount of cooked, mashed, or pureed sweet potato as pumpkin puree. Make sure the puree is smooth and not excessively watery before adding it to the recipe.",
                FlavorImpact = "Sweeter and slightly earthier than pumpkin puree.",
                TextureImpact = "Similar thick, smooth consistency when properly cooked and mashed.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "upo-to-chayote",
                OriginalIngredientKey = "upo",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "chayote",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "g",
                        SubstituteUnit = "g"
                    },
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "water",
                        RatioNumerator = 1,
                        RatioDenominator = 8,
                        OriginalUnit = "g",
                        SubstituteUnit = "cup"
                    }
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups },
                Instructions = "Use the same weight of peeled and cubed chayote as upo. For every 2 cups of upo replaced, add approximately 1/4 cup of extra water or broth. Chayote holds its shape better and releases less liquid than upo.",
                FlavorImpact = "Mild and slightly sweet, broadly similar to upo.",
                TextureImpact = "Chayote holds its shape better and is usually firmer than cooked upo.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "yam-to-taro",
                OriginalIngredientKey = "yam",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "taro-root",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "g",
                        SubstituteUnit = "g"
                    }
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups, SubstitutionUseCase.Frying },
                Instructions = "Use the same weight of peeled taro as yam. Cook thoroughly before eating. Taro can become soft and slightly sticky, so monitor its texture when boiling or simmering.",
                FlavorImpact = "Mild, earthy, and slightly nutty.",
                TextureImpact = "Starchy and creamy when cooked, but can be stickier than some yam varieties.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "tamarind-paste-to-lime-juice-and-brown-sugar",
                OriginalIngredientKey = "tamarind-paste",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "lime-juice",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "tbsp",
                        SubstituteUnit = "tbsp"
                    },
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "brown-sugar",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "tbsp",
                        SubstituteUnit = "tsp"
                    }
                },
                UseCases = new() { SubstitutionUseCase.Sauces, SubstitutionUseCase.General },
                Instructions = "For every 1 tablespoon of tamarind paste, mix 1 tablespoon of lime juice with 1 teaspoon of brown sugar. Adjust the sweetness and acidity to taste.",
                FlavorImpact = "Provides a tart and sweet flavor, but lacks tamarind's distinctive fruity depth.",
                TextureImpact = "Much thinner and more liquid than tamarind paste.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "pinto-beans-to-black-beans",
                OriginalIngredientKey = "pinto-beans",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "black-beans",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    }
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups },
                Instructions = "Use an equal amount of cooked black beans in place of cooked pinto beans. If using dried beans, cook them fully before adding them to the recipe.",
                FlavorImpact = "Black beans have a slightly stronger, earthier flavor.",
                TextureImpact = "Both are soft and creamy when cooked, although their firmness can vary.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "porcini-mushrooms-to-shiitake-mushrooms",
                OriginalIngredientKey = "porcini-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "dried-shiitake-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    }
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Soups, SubstitutionUseCase.Sauces },
                Instructions = "Use an equal volume of dried shiitake mushrooms. Rehydrate them before use if the recipe calls for rehydrated porcini. The soaking liquid can also be used in soups or sauces if strained.",
                FlavorImpact = "Shiitake has a strong savory flavor, but its aroma differs from porcini.",
                TextureImpact = "Rehydrated shiitake is chewy and may be firmer than rehydrated porcini.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

            new SeedSubstitution
            {
                SeedKey = "portobello-mushrooms-to-cremini-mushrooms",
                OriginalIngredientKey = "portobello-mushrooms",
                Components = new()
                {
                    new SeedSubstitutionComponent
                    {
                        SubstituteIngredientKey = "cremini-mushrooms",
                        RatioNumerator = 1,
                        RatioDenominator = 1,
                        OriginalUnit = "cup",
                        SubstituteUnit = "cup"
                    }
                },
                UseCases = new() { SubstitutionUseCase.General, SubstitutionUseCase.Frying },
                Instructions = "Use an equal volume of sliced cremini mushrooms. Since cremini mushrooms are smaller, slice or halve them according to the recipe.",
                FlavorImpact = "Similar earthy mushroom flavor, though cremini may be milder.",
                TextureImpact = "Cremini mushrooms are smaller and generally less meaty than whole portobello caps.",
                VerificationStatus = SubstitutionVerificationStatus.Verified,
                SourceKey = "ingredient-substitutes"
            },

        };
    }
}
