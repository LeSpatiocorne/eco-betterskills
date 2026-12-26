#nullable enable
namespace BetterSkillTree.Tests
{
    using Eco.Mods.BetterSkillTree.Core.Definitions;
    using Eco.Mods.BetterSkillTree.Core.Services;
    using Xunit;

    public sealed class SkillTreeFormatterTests
    {
        private readonly SkillTreeFormatter formatter = new SkillTreeFormatter(BetterSkillTreeDefinition.CreateDefault());

        [Fact]
        public void WelcomeMessage_ExplainsStarterJobsProgressionRecyclingAndCommand()
        {
            var title = this.formatter.FormatWelcomeTitle();
            var message = this.formatter.FormatWelcomeMessage();

            Assert.Contains("Better Skill Tree", title);
            Assert.Contains("Gathering", message);
            Assert.Contains("Campfire Cooking", message);
            Assert.Contains("Mining", message);
            Assert.Contains("Logging", message);
            Assert.Contains("Hunting", message);
            Assert.Contains("Level 7", message);
            Assert.Contains("Recycling", message);
            Assert.Contains("/betterskilltree", message);
        }

        [Fact]
        public void Overview_ListsAllBranchesAndSpecialCategories()
        {
            var overview = this.formatter.FormatOverview();

            Assert.Contains("/betterskilltree carpenter", overview);
            Assert.Contains("/betterskilltree mason", overview);
            Assert.Contains("/betterskilltree cooking", overview);
            Assert.Contains("/betterskilltree smith", overview);
            Assert.Contains("/betterskilltree hunter", overview);
            Assert.Contains("/betterskilltree engineer", overview);
            Assert.Contains("/betterskilltree starter", overview);
            Assert.Contains("/betterskilltree recycling", overview);
            Assert.Contains("/betterskilltree all", overview);
        }

        [Theory]
        [InlineData("carpenter", "Carpenter", "Shipwright")]
        [InlineData("CARPENTRY", "Carpenter", "Paper Milling")]
        [InlineData("mason", "Mason", "Glassworking")]
        [InlineData("cooking", "Cooking", "Cutting Edge Cooking")]
        [InlineData("chef", "Cooking", "Advanced Baking")]
        [InlineData("smith", "Smith", "Advanced Smelting")]
        [InlineData("hunter", "Hunter", "Butchery")]
        [InlineData("engineer", "Engineer", "Industry")]
        [InlineData("starter", "Starter Jobs", "Hunting")]
        [InlineData("recycling", "Recycling", "4x Agriculture Research Paper Advanced")]
        [InlineData("all", "Complete Tree", "Industry")]
        public void TryFormatCategory_ResolvesKnownCategoriesAndAliases(
            string input,
            string expectedTitlePart,
            string expectedBodyPart)
        {
            var ok = this.formatter.TryFormatCategory(input, out var title, out var body);

            Assert.True(ok);
            Assert.Contains(expectedTitlePart, title);
            Assert.Contains(expectedBodyPart, body);
        }

        [Fact]
        public void TryFormatCategory_ReturnsFalseWithValidListForUnknownCategory()
        {
            var ok = this.formatter.TryFormatCategory("alchemy", out var title, out var body);

            Assert.False(ok);
            Assert.Contains("Unknown", title);
            Assert.Contains("carpenter", body);
            Assert.Contains("engineer", body);
        }
    }
}
