#nullable enable
namespace BetterSkillTree.Tests
{
    using System;
    using System.Collections.Generic;
    using Eco.Mods.BetterSkillTree.Core.Definitions;
    using Eco.Mods.BetterSkillTree.Core.Models;
    using Eco.Mods.BetterSkillTree.Core.Services;
    using Xunit;

    public sealed class SkillCostCalculatorTests
    {
        private readonly SkillCostCalculator calculator = new SkillCostCalculator(BetterSkillTreeDefinition.CreateDefault());

        private static Func<string, int> Levels(params (string Key, int Level)[] entries)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var (key, level) in entries)
                map[key] = level;

            return skillKey => map.TryGetValue(skillKey, out var lvl) ? lvl : 0;
        }

        [Theory]
        [InlineData(SkillKeys.SelfImprovement)]
        [InlineData(SkillKeys.Gathering)]
        [InlineData(SkillKeys.CampfireCooking)]
        [InlineData(SkillKeys.Mining)]
        [InlineData(SkillKeys.Logging)]
        [InlineData(SkillKeys.Hunting)]
        public void StarterSkills_AlwaysCostZero(string starterSkill)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(starterSkill, Levels());
            Assert.Equal(0, cost);
        }

        [Theory]
        [InlineData(SkillKeys.Carpentry)]
        [InlineData(SkillKeys.Masonry)]
        [InlineData(SkillKeys.BasicEngineering)]
        public void PaidRootSkills_UseVanillaCost(string rootSkill)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(rootSkill, Levels());
            Assert.Null(cost);
        }

        [Theory]
        [InlineData(SkillKeys.Carpentry, 6, SkillKeys.Shipwright, null)]
        [InlineData(SkillKeys.Carpentry, 7, SkillKeys.Shipwright, 0)]
        [InlineData(SkillKeys.Carpentry, 6, SkillKeys.PaperMilling, null)]
        [InlineData(SkillKeys.Carpentry, 7, SkillKeys.PaperMilling, 0)]
        [InlineData(SkillKeys.Shipwright, 7, SkillKeys.Composites, 0)]
        [InlineData(SkillKeys.PaperMilling, 7, SkillKeys.Composites, 0)]
        [InlineData(SkillKeys.Shipwright, 6, SkillKeys.Composites, null)]
        public void CarpenterBranch_MatchesRules(string prereq, int prereqLevel, string target, int? expectedCost)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(target, Levels((prereq, prereqLevel)));
            Assert.Equal(expectedCost, cost);
        }

        [Fact]
        public void Composites_NotFree_WhenOnlyCarpentryIsSeven()
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Composites,
                Levels((SkillKeys.Carpentry, 7), (SkillKeys.Shipwright, 6), (SkillKeys.PaperMilling, 6)));

            Assert.Null(cost);
        }

        [Theory]
        [InlineData(SkillKeys.Masonry, 6, SkillKeys.Pottery, null)]
        [InlineData(SkillKeys.Masonry, 7, SkillKeys.Pottery, 0)]
        [InlineData(SkillKeys.Masonry, 7, SkillKeys.Glassworking, 0)]
        [InlineData(SkillKeys.Pottery, 7, SkillKeys.AdvancedMasonry, 0)]
        [InlineData(SkillKeys.Glassworking, 7, SkillKeys.AdvancedMasonry, 0)]
        [InlineData(SkillKeys.Pottery, 6, SkillKeys.AdvancedMasonry, null)]
        public void MasonBranch_MatchesRules(string prereq, int prereqLevel, string target, int? expectedCost)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(target, Levels((prereq, prereqLevel)));
            Assert.Equal(expectedCost, cost);
        }

        [Theory]
        [InlineData(SkillKeys.CampfireCooking, 7, SkillKeys.Cooking, 0)]
        [InlineData(SkillKeys.CampfireCooking, 7, SkillKeys.Baking, 0)]
        [InlineData(SkillKeys.CampfireCooking, 6, SkillKeys.Cooking, null)]
        [InlineData(SkillKeys.Cooking, 7, SkillKeys.AdvancedCooking, 0)]
        [InlineData(SkillKeys.Cooking, 7, SkillKeys.Baking, 0)]
        [InlineData(SkillKeys.Baking, 7, SkillKeys.AdvancedBaking, 0)]
        [InlineData(SkillKeys.Baking, 7, SkillKeys.Cooking, 0)]
        [InlineData(SkillKeys.AdvancedCooking, 7, SkillKeys.CuttingEdgeCooking, 0)]
        [InlineData(SkillKeys.AdvancedCooking, 6, SkillKeys.CuttingEdgeCooking, null)]
        public void CookingBranch_MatchesRules(string prereq, int prereqLevel, string target, int? expectedCost)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(target, Levels((prereq, prereqLevel)));
            Assert.Equal(expectedCost, cost);
        }

        [Theory]
        [InlineData(SkillKeys.Mining, 6, SkillKeys.Smelting, null)]
        [InlineData(SkillKeys.Mining, 7, SkillKeys.Smelting, 0)]
        [InlineData(SkillKeys.Mining, 7, SkillKeys.Blacksmith, 0)]
        [InlineData(SkillKeys.Smelting, 7, SkillKeys.AdvancedSmelting, 0)]
        [InlineData(SkillKeys.Smelting, 6, SkillKeys.AdvancedSmelting, null)]
        public void SmithBranch_MatchesRules(string prereq, int prereqLevel, string target, int? expectedCost)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(target, Levels((prereq, prereqLevel)));
            Assert.Equal(expectedCost, cost);
        }

        [Theory]
        [InlineData(SkillKeys.Hunting, 6, SkillKeys.Butchery, null)]
        [InlineData(SkillKeys.Hunting, 7, SkillKeys.Butchery, 0)]
        [InlineData(SkillKeys.Butchery, 7, SkillKeys.Cooking, 0)]
        [InlineData(SkillKeys.Butchery, 6, SkillKeys.Cooking, null)]
        public void HunterBranch_MatchesRules(string prereq, int prereqLevel, string target, int? expectedCost)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(target, Levels((prereq, prereqLevel)));
            Assert.Equal(expectedCost, cost);
        }

        [Theory]
        [InlineData(SkillKeys.BasicEngineering, 6, SkillKeys.Mechanics, null)]
        [InlineData(SkillKeys.BasicEngineering, 7, SkillKeys.Mechanics, 0)]
        [InlineData(SkillKeys.Mechanics, 7, SkillKeys.Electronics, 0)]
        [InlineData(SkillKeys.Electronics, 7, SkillKeys.Industry, 0)]
        [InlineData(SkillKeys.Electronics, 6, SkillKeys.Industry, null)]
        public void EngineerBranch_MatchesRules(string prereq, int prereqLevel, string target, int? expectedCost)
        {
            var cost = this.calculator.CalculateSpecialtyStarCost(target, Levels((prereq, prereqLevel)));
            Assert.Equal(expectedCost, cost);
        }

        [Fact]
        public void GetNewlyUnlockedFreeSkills_ReturnsUnlearnedTargetsAtLevel7()
        {
            var unlocked = this.calculator.GetNewlyUnlockedFreeSkills(
                SkillKeys.Carpentry,
                7,
                Levels((SkillKeys.Carpentry, 7), (SkillKeys.Shipwright, 1)));

            Assert.Single(unlocked);
            Assert.Equal(SkillKeys.PaperMilling, unlocked[0]);
        }

        [Fact]
        public void GetNewlyUnlockedFreeSkills_ReturnsEmptyWhenNotLevel7()
        {
            var unlocked = this.calculator.GetNewlyUnlockedFreeSkills(
                SkillKeys.Carpentry,
                6,
                Levels((SkillKeys.Carpentry, 6)));

            Assert.Empty(unlocked);
        }

        [Fact]
        public void Cooking_IsFree_WhenAnySingleAlternativePrerequisiteIsSeven()
        {
            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Cooking,
                Levels((SkillKeys.CampfireCooking, 7))));

            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Cooking,
                Levels((SkillKeys.Baking, 7))));

            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Cooking,
                Levels((SkillKeys.Butchery, 7))));

            Assert.Null(this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Cooking,
                Levels((SkillKeys.CampfireCooking, 6), (SkillKeys.Baking, 6), (SkillKeys.Butchery, 6))));
        }

        [Fact]
        public void OrBranches_AreFree_WhenOnlyOneAlternativePrerequisiteIsSeven()
        {
            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Baking,
                Levels((SkillKeys.CampfireCooking, 7))));
            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Baking,
                Levels((SkillKeys.Cooking, 7))));

            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Composites,
                Levels((SkillKeys.Shipwright, 7))));
            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.Composites,
                Levels((SkillKeys.PaperMilling, 7))));

            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.AdvancedMasonry,
                Levels((SkillKeys.Pottery, 7))));
            Assert.Equal(0, this.calculator.CalculateSpecialtyStarCost(
                SkillKeys.AdvancedMasonry,
                Levels((SkillKeys.Glassworking, 7))));
        }
    }
}
