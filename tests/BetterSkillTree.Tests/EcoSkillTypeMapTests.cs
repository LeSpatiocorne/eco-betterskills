#nullable enable
namespace BetterSkillTree.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text.RegularExpressions;
    using Eco.Mods.BetterSkillTree.Core.Definitions;
    using Eco.Mods.BetterSkillTree.Core.Models;
    using Xunit;

    public sealed class EcoSkillTypeMapTests
    {
        [Fact]
        public void AllConfiguredSkills_AreDefinedInSkillKeysAndMappedInEcoSkillTypeMap()
        {
            var config = BetterSkillTreeDefinition.CreateDefault();
            var usedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var starter in config.StarterSkills)
                usedKeys.Add(starter);

            foreach (var branch in config.Branches)
            {
                foreach (var root in branch.PaidRootSkills)
                    usedKeys.Add(root);

                foreach (var rule in branch.Rules)
                {
                    usedKeys.Add(rule.TargetSkillKey);
                    foreach (var prereq in rule.Prerequisites)
                        usedKeys.Add(prereq.SkillKey);
                }
            }

            usedKeys.Add(SkillKeys.Recycling);

            var skillKeyConstants = typeof(SkillKeys)
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                .ToDictionary(f => (string)f.GetRawConstantValue()!, f => f.Name, StringComparer.OrdinalIgnoreCase);

            var mapSourcePath = FindEcoSkillTypeMapSource();
            var mapSource = File.ReadAllText(mapSourcePath);
            var mappedConstantNames = Regex.Matches(mapSource, @"SkillKeys\.(\w+)\s*,\s*typeof\((\w+Skill)\)")
                .Select(m => m.Groups[1].Value)
                .ToHashSet(StringComparer.Ordinal);

            foreach (var key in usedKeys)
            {
                Assert.True(skillKeyConstants.TryGetValue(key, out var constantName), $"Skill key '{key}' is not defined in SkillKeys.");
                Assert.Contains(constantName, mappedConstantNames);
            }
        }

        private static string FindEcoSkillTypeMapSource()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "src", "BetterSkillTree.Eco", "EcoSkillTypeMap.cs");
                if (File.Exists(candidate))
                    return candidate;
                dir = dir.Parent;
            }

            throw new FileNotFoundException("Could not locate src/BetterSkillTree.Eco/EcoSkillTypeMap.cs from test base directory.");
        }
    }
}
