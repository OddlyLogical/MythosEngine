# Mythos Engine

Mythos Engine is a local-first, simulation-backed fantasy role-playing engine. The first playable slice is an offline text scene with one character, one NPC, and a persistent world.

From the repository root with the .NET 10 SDK:

```powershell
dotnet build
dotnet test --no-build
dotnet run --project src/Mythos.Cli -- lantern-room.db 42
```

Enter a character name, then try `talk to Mira`, `inspect the chest`, `HP`, `inventory`, and `transcript`. Enter `quit` and run the same command against the same database to resume. The optional number sets the initial seed when the character is created. All play in this slice uses a scripted local interpreter.

See the [architecture](docs/architecture.md), [roadmap](docs/roadmap.md), and [test results](docs/testing.md). The original [master specification](docs/Mythos_Engine_Master_Spec.md), [simulation addendum](docs/Mythos_Autonomous_Simulation_Addendum.md), and [starting instructions](docs/Codex_Start_Here.md) are preserved.

## Release status

This is an offline developer preview. A project license has yet to be selected. The repository contains the source and specifications. Local world databases and generated playthrough art stay with their owner.
