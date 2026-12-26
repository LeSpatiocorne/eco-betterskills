#nullable enable
namespace BetterSkillTree.Tests
{
    using System;
    using System.IO;
    using Eco.Mods.BetterSkillTree.Core.Persistence;
    using Xunit;

    public sealed class PlayerOnboardingStoreTests : IDisposable
    {
        private readonly string tempDir;
        private readonly string storePath;

        public PlayerOnboardingStoreTests()
        {
            this.tempDir = Path.Combine(Path.GetTempPath(), $"bst-tests-{Guid.NewGuid():N}");
            this.storePath = Path.Combine(this.tempDir, "nested", "onboarding.txt");
        }

        [Fact]
        public void TryMarkMethods_PersistAcrossReloadsAndAreIdempotent()
        {
            var store = new PlayerOnboardingStore(this.storePath);

            Assert.False(store.HasReceivedStarterSkills("user-1"));
            Assert.False(store.HasSeenWelcome("user-1"));

            Assert.True(store.TryMarkStarterSkillsGranted("user-1"));
            Assert.False(store.TryMarkStarterSkillsGranted("user-1"));

            Assert.True(store.TryMarkWelcomeShown("user-1"));
            Assert.False(store.TryMarkWelcomeShown("user-1"));

            var reloaded = new PlayerOnboardingStore(this.storePath);
            Assert.True(reloaded.HasReceivedStarterSkills("USER-1"));
            Assert.True(reloaded.HasSeenWelcome("USER-1"));
        }

        [Fact]
        public void Load_IgnoresMalformedLinesAndRecoversGracefully()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(this.storePath)!);
            File.WriteAllText(this.storePath, "{ this is not valid\nunknown|user-x\nstarter|\nwelcome|user-2\n");

            var store = new PlayerOnboardingStore(this.storePath);
            Assert.False(store.HasSeenWelcome("user-1"));
            Assert.True(store.HasSeenWelcome("user-2"));
            Assert.True(store.TryMarkWelcomeShown("user-1"));
        }

        [Fact]
        public void TryMark_SanitizesNewlinesInUserKey()
        {
            var store = new PlayerOnboardingStore(this.storePath);

            Assert.True(store.TryMarkWelcomeShown("user\r\n-injected"));

            var reloaded = new PlayerOnboardingStore(this.storePath);
            Assert.True(reloaded.HasSeenWelcome("user-injected"));
        }

        public void Dispose()
        {
            if (Directory.Exists(this.tempDir))
                Directory.Delete(this.tempDir, recursive: true);
        }
    }
}
