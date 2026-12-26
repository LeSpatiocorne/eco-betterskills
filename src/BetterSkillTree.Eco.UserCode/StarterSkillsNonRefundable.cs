#nullable enable
namespace Eco.Mods.TechTree
{
    /// <summary>
    /// Prevents starter skills granted for free at character creation from being refunded for stars.
    /// (SelfImprovementSkill is already non-refundable in __core__/Skills/SelfImprovement.cs.)
    /// </summary>
    public partial class GatheringSkill
    {
        public override bool CanBeRefunded => false;
    }

    public partial class CampfireCookingSkill
    {
        public override bool CanBeRefunded => false;
    }

    public partial class MiningSkill
    {
        public override bool CanBeRefunded => false;
    }

    public partial class LoggingSkill
    {
        public override bool CanBeRefunded => false;
    }

    public partial class HuntingSkill
    {
        public override bool CanBeRefunded => false;
    }
}
