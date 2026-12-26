#nullable enable
namespace Eco.Mods.BetterSkillTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Mods.BetterSkillTree.Core.Models;
    using Eco.Mods.TechTree;

    /// <summary>
    /// Bidirectional mapping between canonical <see cref="SkillKeys"/> and Eco <see cref="Eco.Gameplay.Skills.Skill"/> types.
    /// </summary>
    public static class EcoSkillTypeMap
    {
        private static readonly Dictionary<string, Type> KeyToType = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
        {
            { SkillKeys.SelfImprovement, typeof(SelfImprovementSkill) },
            { SkillKeys.Gathering, typeof(GatheringSkill) },
            { SkillKeys.CampfireCooking, typeof(CampfireCookingSkill) },
            { SkillKeys.Mining, typeof(MiningSkill) },
            { SkillKeys.Logging, typeof(LoggingSkill) },

            { SkillKeys.Carpentry, typeof(CarpentrySkill) },
            { SkillKeys.Shipwright, typeof(ShipwrightSkill) },
            { SkillKeys.PaperMilling, typeof(PaperMillingSkill) },
            { SkillKeys.Composites, typeof(CompositesSkill) },

            { SkillKeys.Masonry, typeof(MasonrySkill) },
            { SkillKeys.Pottery, typeof(PotterySkill) },
            { SkillKeys.Glassworking, typeof(GlassworkingSkill) },
            { SkillKeys.AdvancedMasonry, typeof(AdvancedMasonrySkill) },

            { SkillKeys.Cooking, typeof(CookingSkill) },
            { SkillKeys.Baking, typeof(BakingSkill) },
            { SkillKeys.AdvancedCooking, typeof(AdvancedCookingSkill) },
            { SkillKeys.AdvancedBaking, typeof(AdvancedBakingSkill) },
            { SkillKeys.CuttingEdgeCooking, typeof(CuttingEdgeCookingSkill) },

            { SkillKeys.Smelting, typeof(SmeltingSkill) },
            { SkillKeys.Blacksmith, typeof(BlacksmithSkill) },
            { SkillKeys.AdvancedSmelting, typeof(AdvancedSmeltingSkill) },

            { SkillKeys.Hunting, typeof(HuntingSkill) },
            { SkillKeys.Butchery, typeof(ButcherySkill) },

            { SkillKeys.BasicEngineering, typeof(BasicEngineeringSkill) },
            { SkillKeys.Mechanics, typeof(MechanicsSkill) },
            { SkillKeys.Electronics, typeof(ElectronicsSkill) },
            { SkillKeys.Industry, typeof(IndustrySkill) },

            { SkillKeys.Recycling, typeof(RecyclingSkill) },
        };

        private static readonly Dictionary<Type, string> TypeToKey = BuildReverseMap();

        private static Dictionary<Type, string> BuildReverseMap()
        {
            var map = new Dictionary<Type, string>(KeyToType.Count);
            foreach (var pair in KeyToType)
                map[pair.Value] = pair.Key;
            return map;
        }

        public static bool TryGetSkillType(string skillKey, out Type? skillType)
        {
            return KeyToType.TryGetValue(skillKey, out skillType);
        }

        public static bool TryGetSkillKey(Type skillType, out string skillKey)
        {
            if (skillType != null && TypeToKey.TryGetValue(skillType, out var found))
            {
                skillKey = found;
                return true;
            }

            skillKey = string.Empty;
            return false;
        }

        public static IReadOnlyCollection<Type> GetAllMappedTypes() => KeyToType.Values;
    }
}
