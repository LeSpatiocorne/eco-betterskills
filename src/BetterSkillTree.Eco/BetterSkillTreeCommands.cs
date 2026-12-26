#nullable enable
namespace Eco.Mods.BetterSkillTree
{
    using System;
    using System.Linq;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.Messaging.Chat.Commands;
    using Eco.Shared.Localization;
    using Eco.Simulation.Time;

    /// <summary>Provides BetterSkillTree chat commands for progression reference and admin debugging.</summary>
    [ChatCommandHandler]
    public static class BetterSkillTreeCommands
    {
        [ChatCommand("Explains the Better Skill Tree mod and displays free specialty unlock trees by category. Usage: /betterskilltree [category]", "bst", ChatAuthorizationLevel.User)]
        public static void BetterSkillTree(User user, string category = "")
        {
            if (user == null) return;

            var formatter = BetterSkillTreePlugin.Formatter;
            if (string.IsNullOrWhiteSpace(category))
            {
                SendPanelOrMessage(user, "Better Skill Tree", formatter.FormatOverview());
                return;
            }

            formatter.TryFormatCategory(category, out var title, out var body);
            SendPanelOrMessage(user, title, body);
        }

        [ChatCommand("Admin debug command: unlocks all skills without learning them (level 0) and grants 99 stars.", ChatAuthorizationLevel.Admin)]
        public static void DebugJobs(User user)
        {
            if (user == null) return;

            var unlockedCount = 0;

            foreach (var tree in SkillTree.AllSkillTrees)
            {
                if (tree?.StaticSkill == null)
                    continue;

                if (!tree.Discovered)
                    tree.TryDiscover(WorldTime.Seconds, user);

                if (tree.Root?.StaticSkill != null)
                    TryUnlockWithoutLearning(user, tree.Root.StaticSkill.Type);

                if (TryUnlockWithoutLearning(user, tree.StaticSkill.Type))
                    unlockedCount++;
            }

            foreach (var scroll in Item.AllItemsIncludingHidden.OfType<SkillScroll>())
            {
                if (scroll.SkillType != null && TryUnlockWithoutLearning(user, scroll.SkillType))
                    unlockedCount++;
            }

            user.UserXP.AddStars(99);
            user.Skillset.RefreshSkills();
            BetterSkillTreePlugin.BindAndRefreshUser(user);

            user.MsgLocStr($"DebugJobs: unlocked {unlockedCount} skill(s) at level 0 and granted 99 stars (total available: {user.UserXP.StarsAvailable}).");
        }

        private static bool TryUnlockWithoutLearning(User user, Type skillType)
        {
            if (user.Skillset.GetSkill(skillType) != null)
                return false;

            var added = user.Skillset.LearnSkill(skillType);
            if (added != null && added.Level > 0)
                added.ForceSetLevel(user, 0);

            return added != null;
        }

        private static void SendPanelOrMessage(User user, string title, string body)
        {
            if (user.Player != null)
            {
                user.Player.OpenInfoPanel(
                    Localizer.DoStr(title),
                    Localizer.DoStr(body),
                    "BetterSkillTree");
                return;
            }

            user.MsgLocStr(body);
        }
    }
}
