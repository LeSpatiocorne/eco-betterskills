#nullable enable
namespace Eco.Mods.BetterSkillTree
{
    using System;
    using Eco.Gameplay.Players;
    using Eco.Mods.BetterSkillTree.Core.Models;
    using Eco.Mods.BetterSkillTree.Core.Persistence;

    /// <summary>Grants the configured starter jobs at level 1 once per citizen.</summary>
    internal sealed class StarterSkillsService
    {
        private readonly BetterSkillTreeConfig config;
        private readonly PlayerOnboardingStore onboardingStore;

        public StarterSkillsService(BetterSkillTreeConfig config, PlayerOnboardingStore onboardingStore)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            this.onboardingStore = onboardingStore ?? throw new ArgumentNullException(nameof(onboardingStore));
        }

        public void EnsureStarterSkills(User user)
        {
            if (user == null) return;

            var userKey = UserIdentityHelper.GetPersistentUserKey(user);
            if (string.IsNullOrWhiteSpace(userKey))
                return;

            var grantedAny = false;
            foreach (var skillKey in this.config.GrantedStarterSkills)
            {
                if (!EcoSkillTypeMap.TryGetSkillType(skillKey, out var skillType) || skillType == null)
                    continue;

                var skill = user.Skillset.GetSkill(skillType) ?? user.Skillset.LearnSkill(skillType);
                if (skill != null && skill.Level < 1)
                {
                    skill.ForceSetLevel(user, 1);
                    grantedAny = true;
                }
            }

            this.onboardingStore.TryMarkStarterSkillsGranted(userKey);
            if (grantedAny)
                user.Skillset.NotifyEffectiveSpecialtyCostChanged();
        }
    }
}
