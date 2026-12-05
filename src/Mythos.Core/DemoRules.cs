using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Mythos.Core;

public enum Intent { Talk, Inspect }
public sealed record PlayerView(string Name, int Hp, bool HasKey);
public sealed record Turn(Guid RequestId, long Sequence, Intent Intent, int? Roll, string Narration, string Input = "");
public sealed record Resolution(Turn Turn, PlayerView Player);

public interface ITextInterpreter
{
    Intent? Interpret(string input, PlayerView player);
}

public sealed class FixtureInterpreter : ITextInterpreter
{
    public Intent? Interpret(string input, PlayerView player) => input.Trim().ToLowerInvariant() switch
    {
        "talk" or "talk to mira" or "ask mira about the chest" => Intent.Talk,
        "inspect" or "inspect the chest" or "look inside the chest" => Intent.Inspect,
        _ => null
    };
}

public static class DemoRules
{
    public static Resolution Resolve(PlayerView player, int seed, long sequence, Guid requestId, Intent intent)
    {
        if (intent == Intent.Talk)
            return new(new(requestId, sequence, intent, null, "Mira says: The chest has a false bottom."), player);
        if (intent != Intent.Inspect)
            throw new ArgumentOutOfRangeException(nameof(intent));
        if (player.HasKey)
            return new(new(requestId, sequence, intent, null, "You already recovered the chest's key."), player);

        Span<byte> input = stackalloc byte[12];
        BinaryPrimitives.WriteInt32LittleEndian(input, seed);
        BinaryPrimitives.WriteInt64LittleEndian(input[4..], sequence);
        var roll = 1 + (int)(BinaryPrimitives.ReadUInt32LittleEndian(SHA256.HashData(input)) % 20);
        var success = roll >= 10;
        var narration = success
            ? "The false bottom slides aside. You recover a brass key."
            : "The panel sticks. Mira points out a pry notch. You can try again.";
        return new(new(requestId, sequence, intent, roll, narration), player with { HasKey = success });
    }
}
