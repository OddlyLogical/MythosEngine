using System.Security.Cryptography;
using Mythos.Cli;
using Mythos.Core;

if (args.Length is < 1 or > 2 || (args.Length == 2 && !int.TryParse(args[1], out _)))
{
    Console.Error.WriteLine("Usage: Mythos.Cli <world.db> [initial-seed]");
    return 2;
}

using var world = new WorldStore(args[0]);
ITextInterpreter interpreter = new FixtureInterpreter();
if (world.Player is null)
{
    Console.Write("Name your character: ");
    var name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
        return 0;
    var seed = args.Length == 2 ? int.Parse(args[1]) : RandomNumberGenerator.GetInt32(int.MaxValue);
    world.Create(name, seed);
}

Console.WriteLine($"{world.Player!.Name}, welcome to the lantern room. Mira stands beside an old chest.");
Console.WriteLine("Try 'talk to Mira', 'inspect the chest', 'HP', 'inventory', 'transcript', or 'quit'.");
while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine()?.Trim();
    if (input is null || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;
    var player = world.Player!;
    switch (input.ToLowerInvariant())
    {
        case "hp":
        case "health":
            Console.WriteLine($"{player.Name}: {player.Hp}/10 HP.");
            break;
        case "inventory":
            Console.WriteLine(player.HasKey ? "Inventory: brass key." : "Inventory: empty.");
            break;
        case "transcript":
            foreach (var turn in world.Transcript())
                PrintTurn(turn);
            break;
        default:
            if (interpreter.Interpret(input, player) is { } intent)
                PrintTurn(world.Execute(Guid.NewGuid(), intent, input));
            else
                Console.WriteLine("Try speaking to Mira or examining the chest. What would you like to do?");
            break;
    }
}
return 0;

static void PrintTurn(Turn turn)
{
    var dice = turn.Roll is int roll ? $"d20 {roll} vs DC 10. " : "";
    Console.WriteLine($"{turn.Sequence}. {turn.Input}: {dice}{turn.Narration}");
}
