#nullable enable
namespace Eco.Mods.BetterSkillTree
{
    using System;
    using Eco.Gameplay.Players;
    using Eco.Mods.BetterSkillTree.Core.Persistence;
    using Eco.Mods.BetterSkillTree.Core.Services;
    using Eco.Shared.Localization;

    /// <summary>Shows the one-time BetterSkillTree explanation dialog when a player first enters the world.</summary>
    internal sealed class WelcomeAlertService
    {
        private readonly PlayerOnboardingStore onboardingStore;
        private readonly SkillTreeFormatter formatter;

        public WelcomeAlertService(PlayerOnboardingStore onboardingStore, SkillTreeFormatter formatter)
        {
            this.onboardingStore = onboardingStore ?? throw new ArgumentNullException(nameof(onboardingStore));
            this.formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        }

        public void TryShowWelcomeAlert(User user)
        {
            // Wait until the client Player object is attached before marking as shown.
            if (user?.Player == null) return;

            var userKey = UserIdentityHelper.GetPersistentUserKey(user);
            if (string.IsNullOrWhiteSpace(userKey) || !this.onboardingStore.TryMarkWelcomeShown(userKey))
                return;

            _ = user.Player.LargeInfoBox(
                Localizer.DoStr(this.formatter.FormatWelcomeTitle()),
                Localizer.DoStr(this.formatter.FormatWelcomeMessage()),
                Localizer.DoStr("Got it!"));
        }
    }
}
