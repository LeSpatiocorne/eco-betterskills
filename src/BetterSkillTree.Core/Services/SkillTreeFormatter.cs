#nullable enable
namespace Eco.Mods.BetterSkillTree.Core.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Eco.Mods.BetterSkillTree.Core.Models;

    /// <summary>
    /// Formats player-facing explanations, welcome alerts, and /betterskilltree category views.
    /// </summary>
    public sealed class SkillTreeFormatter
    {
        private readonly BetterSkillTreeConfig config;

        public SkillTreeFormatter(BetterSkillTreeConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public string FormatWelcomeTitle() => "Welcome to Better Skill Tree";

        public string FormatWelcomeMessage()
        {
            var sb = new StringBuilder();
            sb.AppendLine("This server uses <b>Better Skill Tree</b> to make progression smoother and less star-gated:");
            sb.AppendLine();
            var starterBold = string.Join(", ", this.config.StarterSkills.Select(k => $"<b>{SkillKeys.GetDisplayName(k)}</b>"));
            sb.AppendLine("<b>1. Starter Jobs (Level 1 at start)</b>");
            sb.AppendLine($"Every citizen begins with: {starterBold}.");
            sb.AppendLine();
            sb.AppendLine("<b>2. Free Mastery Progression (Level 7 -> 0 Stars)</b>");
            sb.AppendLine("Reaching <b>Level 7</b> in a specialty makes its follow-up specialties <b>free (0 stars)</b> to learn once you have their Skill Scroll.");
            sb.AppendLine("You can still skip ahead by spending stars as usual, or specialize deeply to unlock the next tier for free.");
            sb.AppendLine();
            sb.AppendLine("<b>3. Rebalanced Recycling</b>");
            sb.AppendLine("The Recycling Skill Book now uses <b>Advanced</b> research papers instead of Modern papers so it can be started earlier.");
            sb.AppendLine();
            sb.AppendLine("<b>Commands</b>");
            sb.AppendLine("- <b>/betterskilltree</b> — Full overview &amp; list of categories");
            sb.AppendLine("- <b>/betterskilltree &lt;category&gt;</b> — View a branch (e.g. <i>carpenter</i>, <i>mason</i>, <i>cooking</i>, <i>smith</i>, <i>hunter</i>, <i>engineer</i>, <i>recycling</i>, <i>starter</i>, <i>all</i>)");
            return sb.ToString().TrimEnd();
        }

        public string FormatOverview()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Better Skill Tree — Overview</b>");
            sb.AppendLine("This mod streamlines Eco's tech progression while keeping collaboration and crafting meaningful:");
            sb.AppendLine();
            sb.AppendLine("<b>How it works</b>");
            var starterPlain = string.Join(", ", this.config.StarterSkills.Select(SkillKeys.GetDisplayName));
            sb.AppendLine($"- <b>Starter Jobs:</b> {starterPlain} start at Level 1.");
            sb.AppendLine("- <b>Mastery Unlocks:</b> Reaching <b>Level 7</b> in a prerequisite specialty reduces the star cost of its follow-up specialties to <b>0 stars</b> (Skill Scroll still required).");
            sb.AppendLine("- <b>Skip Option:</b> You can still spend stars to jump straight to a later specialty without mastering the previous one.");
            sb.AppendLine("- <b>Recycling Rebalance:</b> Recycling Skill Book uses 4x Agriculture Adv., 4x Geology Adv., 4x Dendrology Adv., and 12x Basic Research.");
            sb.AppendLine();
            sb.AppendLine("<b>Available Categories</b>");
            foreach (var branch in this.config.Branches)
                sb.AppendLine($"- <b>/betterskilltree {branch.Id}</b> — {branch.DisplayName}");
            sb.AppendLine("- <b>/betterskilltree starter</b> — Starting jobs");
            sb.AppendLine("- <b>/betterskilltree recycling</b> — Recycling Skill Book recipe");
            sb.AppendLine("- <b>/betterskilltree all</b> — Every category in one view");
            return sb.ToString().TrimEnd();
        }

        public bool TryFormatCategory(string rawCategory, out string title, out string body)
        {
            var normalized = (rawCategory ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(normalized))
            {
                title = "Better Skill Tree";
                body = this.FormatOverview();
                return true;
            }

            if (normalized is "starter" or "starters" or "start")
            {
                title = "Better Skill Tree — Starter Jobs";
                body = this.FormatStarterSection();
                return true;
            }

            if (normalized is "recycling" or "recycle")
            {
                title = "Better Skill Tree — Recycling";
                body = this.FormatRecyclingSection();
                return true;
            }

            if (normalized is "all" or "full")
            {
                title = "Better Skill Tree — Complete Tree";
                body = this.FormatAllBranches();
                return true;
            }

            var branch = this.FindBranch(normalized);
            if (branch != null)
            {
                title = $"Better Skill Tree — {branch.DisplayName}";
                body = this.FormatBranch(branch);
                return true;
            }

            title = "Better Skill Tree — Unknown Category";
            body = $"Unknown category '{rawCategory}'.\n\nValid categories: {this.GetValidCategoryList()}";
            return false;
        }

        public string GetValidCategoryList()
        {
            var names = this.config.Branches.Select(b => b.Id).Concat(new[] { "starter", "recycling", "all" });
            return string.Join(", ", names);
        }

        private SkillTreeBranch? FindBranch(string normalized)
        {
            foreach (var branch in this.config.Branches)
            {
                if (string.Equals(branch.Id, normalized, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(branch.DisplayName, normalized, StringComparison.OrdinalIgnoreCase))
                    return branch;

                foreach (var alias in branch.Aliases)
                {
                    if (string.Equals(alias, normalized, StringComparison.OrdinalIgnoreCase))
                        return branch;
                }
            }

            return null;
        }

        private string FormatStarterSection()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Starter Jobs (Granted at Level 1)</b>");
            sb.AppendLine($"Every citizen starts with these {this.config.StarterSkills.Count} specialties so basic gathering, food, mining, logging, and hunting are immediately available:");
            foreach (var key in this.config.StarterSkills)
                sb.AppendLine($"- {SkillKeys.GetDisplayName(key)}");
            return sb.ToString().TrimEnd();
        }

        private string FormatRecyclingSection()
        {
            var sb = new StringBuilder();
            sb.AppendLine("<b>Recycling Skill Book (Rebalanced)</b>");
            sb.AppendLine("Crafted at the Research Table (Mechanics Lv. 1) with cheaper, earlier research papers:");
            foreach (var item in this.config.RecyclingBookIngredients)
                sb.AppendLine($"- {item.Quantity}x {item.DisplayName}");
            return sb.ToString().TrimEnd();
        }

        private string FormatBranch(SkillTreeBranch branch)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"<b>{branch.DisplayName}</b>");
            sb.AppendLine(branch.Description);
            sb.AppendLine();

            if (branch.PaidRootSkills.Count > 0)
            {
                var roots = string.Join(", ", branch.PaidRootSkills.Select(SkillKeys.GetDisplayName));
                sb.AppendLine($"<b>Paid Entry Point (Stars):</b> {roots}");
            }
            else
            {
                sb.AppendLine("<b>Entry Point:</b> Starter job (free at Level 1)");
            }

            sb.AppendLine();
            sb.AppendLine("<b>Free Level-7 Unlocks (0 Stars + Scroll):</b>");
            foreach (var rule in branch.Rules)
            {
                var prereqs = string.Join(" OR ", rule.Prerequisites.Select(p => $"{SkillKeys.GetDisplayName(p.SkillKey)} Lv.{p.RequiredLevel}"));
                sb.AppendLine($"- {prereqs} -> <b>{SkillKeys.GetDisplayName(rule.TargetSkillKey)}</b> (Free)");
            }

            return sb.ToString().TrimEnd();
        }

        private string FormatAllBranches()
        {
            var sb = new StringBuilder();
            sb.AppendLine(this.FormatStarterSection());
            sb.AppendLine();
            foreach (var branch in this.config.Branches)
            {
                sb.AppendLine(this.FormatBranch(branch));
                sb.AppendLine();
            }
            sb.AppendLine(this.FormatRecyclingSection());
            return sb.ToString().TrimEnd();
        }
    }
}
