#nullable enable
namespace Eco.Mods.BetterSkillTree.Core.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Eco.Mods.BetterSkillTree.Core.Models;

    /// <summary>
    /// Evaluates specialty star costs and detects newly unlocked free specialties
    /// based on the configured <see cref="BetterSkillTreeConfig"/>.
    /// </summary>
    public sealed class SkillCostCalculator
    {
        private readonly HashSet<string> starterSkills;
        private readonly Dictionary<string, List<SkillPrerequisite>> prerequisitesByTarget;
        private readonly Dictionary<string, List<(string TargetSkillKey, int RequiredLevel)>> targetsByPrerequisite;

        public SkillCostCalculator(BetterSkillTreeConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            this.starterSkills = new HashSet<string>(config.StarterSkills, StringComparer.OrdinalIgnoreCase);
            this.prerequisitesByTarget = new Dictionary<string, List<SkillPrerequisite>>(StringComparer.OrdinalIgnoreCase);
            this.targetsByPrerequisite = new Dictionary<string, List<(string, int)>>(StringComparer.OrdinalIgnoreCase);

            foreach (var branch in config.Branches)
            {
                foreach (var rule in branch.Rules)
                {
                    if (!this.prerequisitesByTarget.TryGetValue(rule.TargetSkillKey, out var prereqList))
                    {
                        prereqList = new List<SkillPrerequisite>();
                        this.prerequisitesByTarget[rule.TargetSkillKey] = prereqList;
                    }

                    foreach (var prereq in rule.Prerequisites)
                    {
                        if (!prereqList.Any(p =>
                                string.Equals(p.SkillKey, prereq.SkillKey, StringComparison.OrdinalIgnoreCase) &&
                                p.RequiredLevel == prereq.RequiredLevel))
                        {
                            prereqList.Add(prereq);
                        }

                        if (!this.targetsByPrerequisite.TryGetValue(prereq.SkillKey, out var targetList))
                        {
                            targetList = new List<(string, int)>();
                            this.targetsByPrerequisite[prereq.SkillKey] = targetList;
                        }

                        if (!targetList.Any(t =>
                                string.Equals(t.TargetSkillKey, rule.TargetSkillKey, StringComparison.OrdinalIgnoreCase) &&
                                t.RequiredLevel == prereq.RequiredLevel))
                        {
                            targetList.Add((rule.TargetSkillKey, prereq.RequiredLevel));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Returns 0 if <paramref name="targetSkillKey"/> is a starter skill or has any satisfied
        /// mastery prerequisite; otherwise returns null so Eco's default specialty cost formula applies.
        /// </summary>
        public int? CalculateSpecialtyStarCost(string targetSkillKey, Func<string, int> getSkillLevel)
        {
            if (string.IsNullOrWhiteSpace(targetSkillKey)) return null;
            if (getSkillLevel == null) throw new ArgumentNullException(nameof(getSkillLevel));

            if (this.starterSkills.Contains(targetSkillKey))
                return 0;

            if (!this.prerequisitesByTarget.TryGetValue(targetSkillKey, out var prerequisites))
                return null;

            foreach (var prereq in prerequisites)
            {
                if (getSkillLevel(prereq.SkillKey) >= prereq.RequiredLevel)
                    return 0;
            }

            return null;
        }

        /// <summary>
        /// Returns all downstream skills that just became free to learn because
        /// <paramref name="leveledSkillKey"/> reached <paramref name="newLevel"/>,
        /// excluding skills the player has already learned (level &gt; 0).
        /// </summary>
        public IReadOnlyList<string> GetNewlyUnlockedFreeSkills(
            string leveledSkillKey,
            int newLevel,
            Func<string, int> getSkillLevel)
        {
            if (string.IsNullOrWhiteSpace(leveledSkillKey)) return Array.Empty<string>();
            if (getSkillLevel == null) throw new ArgumentNullException(nameof(getSkillLevel));

            if (!this.targetsByPrerequisite.TryGetValue(leveledSkillKey, out var targets))
                return Array.Empty<string>();

            var unlocked = new List<string>();
            foreach (var (targetSkillKey, requiredLevel) in targets)
            {
                if (newLevel == requiredLevel && getSkillLevel(targetSkillKey) <= 0)
                    unlocked.Add(targetSkillKey);
            }

            return unlocked;
        }

        /// <summary>Returns true if any unlock rule depends on <paramref name="skillKey"/>.</summary>
        public bool IsPrerequisiteSkill(string skillKey)
        {
            return !string.IsNullOrWhiteSpace(skillKey) && this.targetsByPrerequisite.ContainsKey(skillKey);
        }

        /// <summary>Returns all aggregated prerequisites for a given target skill.</summary>
        public IReadOnlyList<SkillPrerequisite> GetPrerequisitesFor(string targetSkillKey)
        {
            return this.prerequisitesByTarget.TryGetValue(targetSkillKey, out var list)
                ? list
                : Array.Empty<SkillPrerequisite>();
        }
    }
}
