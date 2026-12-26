#nullable enable
namespace Eco.Mods.BetterSkillTree.Core.Persistence
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// Thread-safe, zero-dependency UTF-8 text store tracking which players have received
    /// starter skills and seen the one-time welcome alert.
    /// </summary>
    public sealed class PlayerOnboardingStore
    {
        private const string StarterPrefix = "starter|";
        private const string WelcomePrefix = "welcome|";

        private readonly string filePath;
        private readonly object syncLock = new object();
        private HashSet<string> starterSkillsGranted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private HashSet<string> welcomeShown = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public PlayerOnboardingStore(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path must not be empty.", nameof(filePath));

            this.filePath = filePath;
            this.Load();
        }

        public bool HasReceivedStarterSkills(string userKey)
        {
            var sanitized = SanitizeKey(userKey);
            if (string.IsNullOrEmpty(sanitized)) return false;

            lock (this.syncLock)
                return this.starterSkillsGranted.Contains(sanitized);
        }

        public bool HasSeenWelcome(string userKey)
        {
            var sanitized = SanitizeKey(userKey);
            if (string.IsNullOrEmpty(sanitized)) return false;

            lock (this.syncLock)
                return this.welcomeShown.Contains(sanitized);
        }

        /// <summary>Marks starter skills as granted for <paramref name="userKey"/>; returns false if already marked.</summary>
        public bool TryMarkStarterSkillsGranted(string userKey)
        {
            var sanitized = SanitizeKey(userKey);
            if (string.IsNullOrEmpty(sanitized)) return false;

            lock (this.syncLock)
            {
                if (!this.starterSkillsGranted.Add(sanitized))
                    return false;

                this.Save();
                return true;
            }
        }

        /// <summary>Marks the welcome alert as shown for <paramref name="userKey"/>; returns false if already marked.</summary>
        public bool TryMarkWelcomeShown(string userKey)
        {
            var sanitized = SanitizeKey(userKey);
            if (string.IsNullOrEmpty(sanitized)) return false;

            lock (this.syncLock)
            {
                if (!this.welcomeShown.Add(sanitized))
                    return false;

                this.Save();
                return true;
            }
        }

        private static string SanitizeKey(string? userKey)
        {
            if (string.IsNullOrWhiteSpace(userKey))
                return string.Empty;

            return userKey.Replace("\r", string.Empty).Replace("\n", string.Empty).Trim();
        }

        private void Load()
        {
            lock (this.syncLock)
            {
                if (!File.Exists(this.filePath))
                    return;

                try
                {
                    var starterSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    var welcomeSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    foreach (var rawLine in File.ReadAllLines(this.filePath, Encoding.UTF8))
                    {
                        var line = rawLine.Trim();
                        if (string.IsNullOrEmpty(line) || line.StartsWith("#", StringComparison.Ordinal))
                            continue;

                        if (line.StartsWith(StarterPrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            var key = SanitizeKey(line.Substring(StarterPrefix.Length));
                            if (!string.IsNullOrEmpty(key))
                                starterSet.Add(key);
                        }
                        else if (line.StartsWith(WelcomePrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            var key = SanitizeKey(line.Substring(WelcomePrefix.Length));
                            if (!string.IsNullOrEmpty(key))
                                welcomeSet.Add(key);
                        }
                    }

                    this.starterSkillsGranted = starterSet;
                    this.welcomeShown = welcomeSet;
                }
                catch (IOException)
                {
                    this.starterSkillsGranted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    this.welcomeShown = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                }
            }
        }

        private void Save()
        {
            var directory = Path.GetDirectoryName(this.filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var sb = new StringBuilder();
            sb.AppendLine("# BetterSkillTree onboarding state (one entry per line: starter|<userKey> or welcome|<userKey>)");

            foreach (var key in this.starterSkillsGranted.OrderBy(k => k, StringComparer.OrdinalIgnoreCase))
                sb.Append(StarterPrefix).AppendLine(key);

            foreach (var key in this.welcomeShown.OrderBy(k => k, StringComparer.OrdinalIgnoreCase))
                sb.Append(WelcomePrefix).AppendLine(key);

            var tempPath = $"{this.filePath}.tmp";
            File.WriteAllText(tempPath, sb.ToString(), Encoding.UTF8);
            File.Move(tempPath, this.filePath, overwrite: true);
        }
    }
}
