#nullable enable
namespace Eco.Mods.BetterSkillTree
{
    using System;
    using Eco.Gameplay.Players;

    /// <summary>Resolves a stable identifier for persisting per-player onboarding state.</summary>
    internal static class UserIdentityHelper
    {
        public static string GetPersistentUserKey(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (!string.IsNullOrWhiteSpace(user.StrangeId)) return user.StrangeId;
            if (!string.IsNullOrWhiteSpace(user.SteamId)) return user.SteamId;
            return user.Name ?? string.Empty;
        }
    }
}
