#nullable enable
namespace Eco.Mods.TechTree
{
    using Eco.Gameplay.Items.Recipes;

    /// <summary>
    /// Rebalances the Recycling Skill Book recipe so it can be unlocked earlier
    /// using Advanced research papers instead of Modern research papers.
    /// </summary>
    public partial class RecyclingSkillBookRecipe
    {
        partial void ModsPreInitialize()
        {
            if (this.Recipes == null || this.Recipes.Count == 0)
                return;

            var ingredients = this.Recipes[0].Ingredients;
            ingredients.Clear();
            ingredients.AddRange(new[]
            {
                new IngredientElement(typeof(AgricultureResearchPaperAdvancedItem), 4, typeof(MechanicsSkill)),
                new IngredientElement(typeof(GeologyResearchPaperAdvancedItem), 4, typeof(MechanicsSkill)),
                new IngredientElement(typeof(DendrologyResearchPaperAdvancedItem), 4, typeof(MechanicsSkill)),
                new IngredientElement("Basic Research", 12, typeof(MechanicsSkill)),
            });
        }
    }
}
