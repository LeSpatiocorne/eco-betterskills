#nullable enable
namespace Eco.Mods.BetterSkillTree.Core.Definitions
{
    using System.Collections.Generic;
    using Eco.Mods.BetterSkillTree.Core.Models;

    /// <summary>
    /// Single source of truth for the BetterSkillTree progression rework,
    /// starter jobs, and Recycling Skill Book rebalance.
    /// </summary>
    public static class BetterSkillTreeDefinition
    {
        public static BetterSkillTreeConfig CreateDefault()
        {
            var starterSkills = new[]
            {
                SkillKeys.SelfImprovement,
                SkillKeys.Gathering,
                SkillKeys.CampfireCooking,
                SkillKeys.Mining,
                SkillKeys.Logging,
                SkillKeys.Hunting,
            };

            // Self Improvement is already forced at level 1 by vanilla Eco.
            var grantedStarterSkills = new[]
            {
                SkillKeys.Gathering,
                SkillKeys.CampfireCooking,
                SkillKeys.Mining,
                SkillKeys.Logging,
                SkillKeys.Hunting,
            };

            var branches = new[]
            {
                new SkillTreeBranch(
                    Id: "carpenter",
                    DisplayName: "Carpenter",
                    Description: "Carpentry is the paid entry point of the woodworking chain. Mastering it unlocks maritime and paper crafts for free.",
                    Aliases: new[] { "carpentry", "wood", "woodworking" },
                    PaidRootSkills: new[] { SkillKeys.Carpentry },
                    Rules: new[]
                    {
                        new SkillUnlockRule(SkillKeys.Shipwright, new[] { new SkillPrerequisite(SkillKeys.Carpentry, 7) }),
                        new SkillUnlockRule(SkillKeys.PaperMilling, new[] { new SkillPrerequisite(SkillKeys.Carpentry, 7) }),
                        new SkillUnlockRule(SkillKeys.Composites, new[]
                        {
                            new SkillPrerequisite(SkillKeys.Shipwright, 7),
                            new SkillPrerequisite(SkillKeys.PaperMilling, 7),
                        }),
                    }),

                new SkillTreeBranch(
                    Id: "mason",
                    DisplayName: "Mason",
                    Description: "Masonry is the paid entry point of the stonework chain. Mastering it unlocks ceramics and glassworking for free.",
                    Aliases: new[] { "masonry", "stone", "stonework" },
                    PaidRootSkills: new[] { SkillKeys.Masonry },
                    Rules: new[]
                    {
                        new SkillUnlockRule(SkillKeys.Pottery, new[] { new SkillPrerequisite(SkillKeys.Masonry, 7) }),
                        new SkillUnlockRule(SkillKeys.Glassworking, new[] { new SkillPrerequisite(SkillKeys.Masonry, 7) }),
                        new SkillUnlockRule(SkillKeys.AdvancedMasonry, new[]
                        {
                            new SkillPrerequisite(SkillKeys.Pottery, 7),
                            new SkillPrerequisite(SkillKeys.Glassworking, 7),
                        }),
                    }),

                new SkillTreeBranch(
                    Id: "cooking",
                    DisplayName: "Cooking",
                    Description: "Every citizen starts with Campfire Cooking. Mastering it opens both Cooking and Baking for free, and each branches onward.",
                    Aliases: new[] { "chef", "cook", "baking", "culinary" },
                    PaidRootSkills: System.Array.Empty<string>(),
                    Rules: new[]
                    {
                        new SkillUnlockRule(SkillKeys.Cooking, new[] { new SkillPrerequisite(SkillKeys.CampfireCooking, 7) }),
                        new SkillUnlockRule(SkillKeys.Baking, new[] { new SkillPrerequisite(SkillKeys.CampfireCooking, 7) }),
                        new SkillUnlockRule(SkillKeys.AdvancedCooking, new[] { new SkillPrerequisite(SkillKeys.Cooking, 7) }),
                        new SkillUnlockRule(SkillKeys.Baking, new[] { new SkillPrerequisite(SkillKeys.Cooking, 7) }),
                        new SkillUnlockRule(SkillKeys.AdvancedBaking, new[] { new SkillPrerequisite(SkillKeys.Baking, 7) }),
                        new SkillUnlockRule(SkillKeys.Cooking, new[] { new SkillPrerequisite(SkillKeys.Baking, 7) }),
                        new SkillUnlockRule(SkillKeys.CuttingEdgeCooking, new[] { new SkillPrerequisite(SkillKeys.AdvancedCooking, 7) }),
                    }),

                new SkillTreeBranch(
                    Id: "smith",
                    DisplayName: "Smith",
                    Description: "Everyone starts with Mining. Reaching level 7 in Mining unlocks both Smelting and Blacksmith for free.",
                    Aliases: new[] { "smithing", "smelting", "blacksmith", "metal", "mining" },
                    PaidRootSkills: System.Array.Empty<string>(),
                    Rules: new[]
                    {
                        new SkillUnlockRule(SkillKeys.Smelting, new[] { new SkillPrerequisite(SkillKeys.Mining, 7) }),
                        new SkillUnlockRule(SkillKeys.Blacksmith, new[] { new SkillPrerequisite(SkillKeys.Mining, 7) }),
                        new SkillUnlockRule(SkillKeys.AdvancedSmelting, new[] { new SkillPrerequisite(SkillKeys.Smelting, 7) }),
                    }),

                new SkillTreeBranch(
                    Id: "hunter",
                    DisplayName: "Hunter",
                    Description: "Everyone starts with Hunting. Mastering Hunting unlocks Butchery, which in turn connects back into Cooking for free.",
                    Aliases: new[] { "hunting", "butchery" },
                    PaidRootSkills: System.Array.Empty<string>(),
                    Rules: new[]
                    {
                        new SkillUnlockRule(SkillKeys.Butchery, new[] { new SkillPrerequisite(SkillKeys.Hunting, 7) }),
                        new SkillUnlockRule(SkillKeys.Cooking, new[] { new SkillPrerequisite(SkillKeys.Butchery, 7) }),
                    }),

                new SkillTreeBranch(
                    Id: "engineer",
                    DisplayName: "Engineer",
                    Description: "Basic Engineering is the paid entry point of the industrial chain, unlocking Mechanics, Electronics, and Industry step by step.",
                    Aliases: new[] { "engineering", "mechanics", "electronics", "industry" },
                    PaidRootSkills: new[] { SkillKeys.BasicEngineering },
                    Rules: new[]
                    {
                        new SkillUnlockRule(SkillKeys.Mechanics, new[] { new SkillPrerequisite(SkillKeys.BasicEngineering, 7) }),
                        new SkillUnlockRule(SkillKeys.Electronics, new[] { new SkillPrerequisite(SkillKeys.Mechanics, 7) }),
                        new SkillUnlockRule(SkillKeys.Industry, new[] { new SkillPrerequisite(SkillKeys.Electronics, 7) }),
                    }),
            };

            var recyclingIngredients = new[]
            {
                new RecipeIngredientSpec("AgricultureResearchPaperAdvancedItem", "Agriculture Research Paper Advanced", 4),
                new RecipeIngredientSpec("GeologyResearchPaperAdvancedItem", "Geology Research Paper Advanced", 4),
                new RecipeIngredientSpec("DendrologyResearchPaperAdvancedItem", "Dendrology Research Paper Advanced", 4),
                new RecipeIngredientSpec("Basic Research", "Basic Research", 12, IsTag: true),
            };

            var recyclingExpensiveIngredients = new[]
            {
                new RecipeIngredientSpec("AgricultureResearchPaperAdvancedItem", "Agriculture Research Paper Advanced", 12),
                new RecipeIngredientSpec("GeologyResearchPaperAdvancedItem", "Geology Research Paper Advanced", 12),
                new RecipeIngredientSpec("DendrologyResearchPaperAdvancedItem", "Dendrology Research Paper Advanced", 12),
                new RecipeIngredientSpec("Basic Research", "Basic Research", 36, IsTag: true),
            };

            return new BetterSkillTreeConfig(
                StarterSkills: starterSkills,
                GrantedStarterSkills: grantedStarterSkills,
                Branches: branches,
                RecyclingBookIngredients: recyclingIngredients,
                RecyclingBookExpensiveIngredients: recyclingExpensiveIngredients);
        }
    }
}
