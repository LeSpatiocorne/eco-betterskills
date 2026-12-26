#nullable enable
namespace Eco.Mods.BetterSkillTree.Core.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>Canonical string keys for every skill referenced by BetterSkillTree.</summary>
    public static class SkillKeys
    {
        public const string SelfImprovement = "SelfImprovement";
        public const string Gathering = "Gathering";
        public const string CampfireCooking = "CampfireCooking";
        public const string Mining = "Mining";
        public const string Logging = "Logging";

        public const string Carpentry = "Carpentry";
        public const string Shipwright = "Shipwright";
        public const string PaperMilling = "PaperMilling";
        public const string Composites = "Composites";

        public const string Masonry = "Masonry";
        public const string Pottery = "Pottery";
        public const string Glassworking = "Glassworking";
        public const string AdvancedMasonry = "AdvancedMasonry";

        public const string Cooking = "Cooking";
        public const string Baking = "Baking";
        public const string AdvancedCooking = "AdvancedCooking";
        public const string AdvancedBaking = "AdvancedBaking";
        public const string CuttingEdgeCooking = "CuttingEdgeCooking";

        public const string Smelting = "Smelting";
        public const string Blacksmith = "Blacksmith";
        public const string AdvancedSmelting = "AdvancedSmelting";

        public const string Hunting = "Hunting";
        public const string Butchery = "Butchery";

        public const string BasicEngineering = "BasicEngineering";
        public const string Mechanics = "Mechanics";
        public const string Electronics = "Electronics";
        public const string Industry = "Industry";

        public const string Recycling = "Recycling";

        private static readonly IReadOnlyDictionary<string, string> DisplayNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { SelfImprovement, "Self Improvement" },
                { Gathering, "Gathering" },
                { CampfireCooking, "Campfire Cooking" },
                { Mining, "Mining" },
                { Logging, "Logging" },
                { Carpentry, "Carpentry" },
                { Shipwright, "Shipwright" },
                { PaperMilling, "Paper Milling" },
                { Composites, "Composites" },
                { Masonry, "Masonry" },
                { Pottery, "Pottery" },
                { Glassworking, "Glassworking" },
                { AdvancedMasonry, "Advanced Masonry" },
                { Cooking, "Cooking" },
                { Baking, "Baking" },
                { AdvancedCooking, "Advanced Cooking" },
                { AdvancedBaking, "Advanced Baking" },
                { CuttingEdgeCooking, "Cutting Edge Cooking" },
                { Smelting, "Smelting" },
                { Blacksmith, "Blacksmith" },
                { AdvancedSmelting, "Advanced Smelting" },
                { Hunting, "Hunting" },
                { Butchery, "Butchery" },
                { BasicEngineering, "Basic Engineering" },
                { Mechanics, "Mechanics" },
                { Electronics, "Electronics" },
                { Industry, "Industry" },
                { Recycling, "Recycling" },
            };

        /// <summary>Returns the human-readable display name for a canonical skill key.</summary>
        public static string GetDisplayName(string skillKey)
        {
            return DisplayNames.TryGetValue(skillKey, out var name) ? name : skillKey;
        }
    }

    /// <summary>A single level prerequisite that grants free (0-star) learning of a downstream skill.</summary>
    public sealed record SkillPrerequisite(string SkillKey, int RequiredLevel = 7);

    /// <summary>
    /// Defines a target skill and the alternative prerequisites that unlock it for free.
    /// Learning is free if ANY prerequisite in <see cref="Prerequisites"/> is satisfied.
    /// </summary>
    public sealed record SkillUnlockRule(
        string TargetSkillKey,
        IReadOnlyList<SkillPrerequisite> Prerequisites);

    /// <summary>Represents a logical profession branch displayed in /betterskilltree.</summary>
    public sealed record SkillTreeBranch(
        string Id,
        string DisplayName,
        string Description,
        IReadOnlyList<string> Aliases,
        IReadOnlyList<string> PaidRootSkills,
        IReadOnlyList<SkillUnlockRule> Rules);

    /// <summary>Describes a single ingredient in a rebalanced recipe.</summary>
    public sealed record RecipeIngredientSpec(
        string ItemKey,
        string DisplayName,
        int Quantity,
        bool IsTag = false);

    /// <summary>Immutable root configuration for all BetterSkillTree rules.</summary>
    public sealed record BetterSkillTreeConfig(
        IReadOnlyList<string> StarterSkills,
        IReadOnlyList<string> GrantedStarterSkills,
        IReadOnlyList<SkillTreeBranch> Branches,
        IReadOnlyList<RecipeIngredientSpec> RecyclingBookIngredients,
        IReadOnlyList<RecipeIngredientSpec> RecyclingBookExpensiveIngredients);
}
