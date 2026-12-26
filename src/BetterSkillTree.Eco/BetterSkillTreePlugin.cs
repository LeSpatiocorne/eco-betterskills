#nullable enable
namespace Eco.Mods.BetterSkillTree
{
    using System;
    using System.Collections.Concurrent;
    using System.ComponentModel;
    using System.IO;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using Eco.Core.Plugins.Interfaces;
    using Eco.Core.Utils;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Gameplay.Systems.Messaging.Notifications;
    using Eco.Mods.BetterSkillTree.Core.Definitions;
    using Eco.Mods.BetterSkillTree.Core.Models;
    using Eco.Mods.BetterSkillTree.Core.Persistence;
    using Eco.Mods.BetterSkillTree.Core.Services;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Services;

    /// <summary>Registers BetterSkillTree metadata with Eco's ModKit.</summary>
    public sealed class BetterSkillTreeModInit : IModInit
    {
        public static ModRegistration Register() => new ModRegistration
        {
            ModName = "BetterSkillTree",
            ModDisplayName = Localizer.DoStr("Better Skill Tree"),
            ModDescription = Localizer.DoStr("Rebalances Eco's skill tree with 6 starter jobs, free level-7 specialty unlocks, and a cheaper Recycling Skill Book."),
        };
    }

    /// <summary>
    /// Entry point for the BetterSkillTree mod. Registers star-cost overrides,
    /// starter job grants, welcome alerts, Recycling expensive variants, and skill-level notifications.
    /// </summary>
    public sealed class BetterSkillTreePlugin : IModKitPlugin, IInitializablePlugin
    {
        internal static readonly BetterSkillTreeConfig Config = BetterSkillTreeDefinition.CreateDefault();
        internal static readonly SkillCostCalculator Calculator = new SkillCostCalculator(Config);
        internal static readonly SkillTreeFormatter Formatter = new SkillTreeFormatter(Config);

        private static readonly ConditionalWeakTable<Skillset, object> BoundSkillsets = new ConditionalWeakTable<Skillset, object>();
        private static readonly ConditionalWeakTable<Skill, object> BoundSkills = new ConditionalWeakTable<Skill, object>();
        private static readonly ConcurrentDictionary<(string UserKey, Type SkillType), int> LastNotifiedLevels = new ConcurrentDictionary<(string, Type), int>();
        private static readonly ConcurrentDictionary<string, byte> ActiveRefreshes = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);

        private StarterSkillsService? starterSkillsService;
        private WelcomeAlertService? welcomeAlertService;

        public string GetCategory() => Localizer.DoStr("Mods");
        public string GetStatus() => Localizer.DoStr("Active");
        public override string ToString() => Localizer.DoStr("Better Skill Tree");

        public void Initialize(TimedTask timer)
        {
            // Keep Expensive collaboration preset aligned with the rebalanced Advanced-paper Recycling recipe.
            var expensiveIngredients = Config.RecyclingBookExpensiveIngredients
                .Select(CreateIngredientElement)
                .ToArray();

            RecipeVariant.Register<RecyclingSkillBookRecipe>(
                DifficultySettingsConfig.SkillbookRecipesExpensive,
                expensiveIngredients);

            var storagePath = Path.Combine(Directory.GetCurrentDirectory(), "Storage", "BetterSkillTree_Onboarding.txt");
            var onboardingStore = new PlayerOnboardingStore(storagePath);

            this.starterSkillsService = new StarterSkillsService(Config, onboardingStore);
            this.welcomeAlertService = new WelcomeAlertService(onboardingStore, Formatter);

            HookSpecialtyStarCost();

            Skillset.UserSkillLevelChangedEvent.Add(HandleSkillLevelChanged);
            Skill.SpecialtyAbandonedEvent.Add((user, _) =>
            {
                if (user != null)
                    BindAndRefreshUser(user);
            });
            Skill.OnSkillsChanged.Add(() =>
            {
                foreach (var u in UserManager.Users)
                {
                    if (u != null)
                        BindAndRefreshUser(u);
                }
            });

            UserManager.NewUserJoinedEvent.Add(user =>
            {
                if (user == null) return;
                this.starterSkillsService?.EnsureStarterSkills(user);
                BindAndRefreshUser(user);
            });
            UserManager.OnUserLoggedIn.Add(user =>
            {
                if (user == null) return;
                this.starterSkillsService?.EnsureStarterSkills(user);
                this.welcomeAlertService?.TryShowWelcomeAlert(user);
                BindAndRefreshUser(user);
            });

            foreach (var user in UserManager.Users)
            {
                if (user != null)
                    BindAndRefreshUser(user);
            }
        }

        internal static void BindAndRefreshUser(User user)
        {
            if (user?.Skillset == null) return;

            var skillset = user.Skillset;
            if (!BoundSkillsets.TryGetValue(skillset, out _))
            {
                BoundSkillsets.Add(skillset, new object());
                skillset.OnSkillLevelChanged.Add(skill =>
                {
                    if (skill != null)
                        HandleSkillLevelChanged(user, skill);
                });
            }

            foreach (var skill in skillset.Skills)
            {
                if (skill == null || BoundSkills.TryGetValue(skill, out _))
                    continue;

                BoundSkills.Add(skill, new object());
                var capturedSkill = skill;
                skill.PropertyChanged += (_, e) =>
                {
                    if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == nameof(Skill.Level))
                        HandleSkillLevelChanged(user, capturedSkill);
                };
            }

            var userKey = UserIdentityHelper.GetPersistentUserKey(user);
            if (!ActiveRefreshes.TryAdd(userKey, 0))
                return;

            try
            {
                skillset.NotifyEffectiveSpecialtyCostChanged();
            }
            finally
            {
                ActiveRefreshes.TryRemove(userKey, out _);
            }
        }

        private static void HookSpecialtyStarCost()
        {
            var previousCalculator = Skill.CalculateStarsNeededForSpecialty;
            Skill.CalculateStarsNeededForSpecialty = (user, skillType) =>
            {
                if (user != null && EcoSkillTypeMap.TryGetSkillKey(skillType, out var targetKey))
                {
                    var customCost = Calculator.CalculateSpecialtyStarCost(
                        targetKey,
                        key => GetUserSkillLevel(user, key));

                    if (customCost.HasValue)
                        return customCost.Value;
                }

                return previousCalculator?.Invoke(user, skillType);
            };
        }

        private static void HandleSkillLevelChanged(User user, Skill skill)
        {
            if (user == null || skill == null) return;

            BindAndRefreshUser(user);

            var skillType = skill.GetType();
            if (!EcoSkillTypeMap.TryGetSkillKey(skillType, out var leveledKey))
                return;

            var userKey = UserIdentityHelper.GetPersistentUserKey(user);
            var notifKey = (userKey, skillType);

            if (skill.Level < 7)
            {
                LastNotifiedLevels[notifKey] = skill.Level;
                return;
            }

            if (LastNotifiedLevels.TryGetValue(notifKey, out var previousLevel) && previousLevel >= skill.Level)
                return;

            LastNotifiedLevels[notifKey] = skill.Level;

            var newlyUnlocked = Calculator.GetNewlyUnlockedFreeSkills(
                leveledKey,
                skill.Level,
                key => GetUserSkillLevel(user, key));

            if (newlyUnlocked.Count == 0)
                return;

            var unlockedNames = string.Join(", ", newlyUnlocked.Select(SkillKeys.GetDisplayName));
            NotificationManager.ServerMessageToPlayer(
                Localizer.Format(
                    "Mastery reached! Reaching level {0} in {1} made the following specialties free to learn (0 stars, scroll still required): {2}",
                    skill.Level,
                    SkillKeys.GetDisplayName(leveledKey),
                    unlockedNames),
                user,
                style: NotificationStyle.Info);
        }

        private static int GetUserSkillLevel(User user, string skillKey)
        {
            if (!EcoSkillTypeMap.TryGetSkillType(skillKey, out var skillType) || skillType == null)
                return 0;

            var skill = user.Skillset.GetSkill(skillType)
                ?? user.Skillset.Skills.FirstOrDefault(s => s.GetType() == skillType);

            return skill?.Level ?? 0;
        }

        private static IngredientElement CreateIngredientElement(RecipeIngredientSpec spec)
        {
            if (spec.IsTag)
                return new IngredientElement(spec.ItemKey, spec.Quantity, true);

            return spec.ItemKey switch
            {
                "AgricultureResearchPaperAdvancedItem" => new IngredientElement(typeof(AgricultureResearchPaperAdvancedItem), spec.Quantity, true),
                "GeologyResearchPaperAdvancedItem" => new IngredientElement(typeof(GeologyResearchPaperAdvancedItem), spec.Quantity, true),
                "DendrologyResearchPaperAdvancedItem" => new IngredientElement(typeof(DendrologyResearchPaperAdvancedItem), spec.Quantity, true),
                _ => throw new InvalidOperationException($"Unsupported Recycling ingredient key: {spec.ItemKey}"),
            };
        }
    }
}
