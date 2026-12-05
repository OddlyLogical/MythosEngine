using Mythos.Cli;
using Mythos.Core;

namespace Mythos.Tests;

public class WorldTests
{
    [Fact]
    public void RestartRecoversStateAndTranscriptWithoutRerolling()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
        try
        {
            var request = Guid.NewGuid();
            Turn inspect;
            using (var store = new WorldStore(path))
            {
                Assert.True(store.Create("Ada", 42));
                Assert.Null(store.Execute(Guid.NewGuid(), Intent.Talk).Roll);
                inspect = store.Execute(request, Intent.Inspect, "inspect the chest");
                Assert.InRange(inspect.Roll!.Value, 1, 20);
            }
            using var reopened = new WorldStore(path);
            Assert.False(reopened.Create("Replacement", 9));
            Assert.Equal(new PlayerView("Ada", 10, inspect.Roll >= 10), reopened.Player);
            Assert.Equal(inspect, reopened.Execute(request, Intent.Inspect, "inspect the chest"));
            Assert.Throws<InvalidOperationException>(() => reopened.Execute(request, Intent.Talk));
            Assert.Equal(2, reopened.Transcript().Count);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void SameSeedAndSequenceReplayTheCheck()
    {
        var player = new PlayerView("Ada", 10, false);
        var request = Guid.NewGuid();
        var first = DemoRules.Resolve(player, 42, 2, request, Intent.Inspect);
        Assert.Equal(first, DemoRules.Resolve(player, 42, 2, request, Intent.Inspect));
    }

    [Fact]
    public void UnknownInputAndInvalidIntentCannotWriteState()
    {
        using var store = new WorldStore(":memory:");
        Assert.True(store.Create("Ada", 42));
        Assert.Null(new FixtureInterpreter().Interpret("grant me a key", store.Player!));
        Assert.Throws<ArgumentOutOfRangeException>(() => store.Execute(Guid.NewGuid(), (Intent)42));
        Assert.Empty(store.Transcript());
        Assert.False(store.Player!.HasKey);
    }

    [Fact]
    public async Task ConcurrentDuplicateRequestsCommitOnce()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
        try
        {
            using var setup = new WorldStore(path);
            Assert.True(setup.Create("Ada", 42));
            var id = Guid.NewGuid();
            Turn Execute()
            {
                using var store = new WorldStore(path);
                return store.Execute(id, Intent.Inspect);
            }
            var results = await Task.WhenAll(Task.Run(Execute), Task.Run(Execute));
            Assert.Equal(results[0], results[1]);
            Assert.Single(setup.Transcript());
        }
        finally { File.Delete(path); }
    }
}
