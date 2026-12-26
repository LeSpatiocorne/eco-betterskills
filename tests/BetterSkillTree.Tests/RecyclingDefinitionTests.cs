#nullable enable
namespace BetterSkillTree.Tests
{
    using System.Linq;
    using Eco.Mods.BetterSkillTree.Core.Definitions;
    using Xunit;

    public sealed class RecyclingDefinitionTests
    {
        [Fact]
        public void RecyclingBookIngredients_MatchAgentsSpec()
        {
            var config = BetterSkillTreeDefinition.CreateDefault();
            var ingredients = config.RecyclingBookIngredients;

            Assert.Equal(4, ingredients.Count);
            Assert.Equal(4, ingredients.Single(i => i.ItemKey == "AgricultureResearchPaperAdvancedItem").Quantity);
            Assert.Equal(4, ingredients.Single(i => i.ItemKey == "GeologyResearchPaperAdvancedItem").Quantity);
            Assert.Equal(4, ingredients.Single(i => i.ItemKey == "DendrologyResearchPaperAdvancedItem").Quantity);
            Assert.Equal(12, ingredients.Single(i => i.ItemKey == "Basic Research" && i.IsTag).Quantity);
            Assert.DoesNotContain(ingredients, i => i.ItemKey.Contains("Modern"));
        }
    }
}
