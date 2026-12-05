using Microsoft.Data.Sqlite;
using Mythos.Core;

namespace Mythos.Cli;

public sealed class WorldStore : IDisposable
{
    private readonly SqliteConnection connection;

    public WorldStore(string path)
    {
        connection = new(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
        connection.Open();
        using var tx = connection.BeginTransaction();
        using var schema = Command(tx, """
            CREATE TABLE IF NOT EXISTS player (
                id INTEGER PRIMARY KEY CHECK (id = 1), name TEXT NOT NULL,
                hp INTEGER NOT NULL, has_key INTEGER NOT NULL, seed INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS turns (
                sequence INTEGER PRIMARY KEY, request_id TEXT NOT NULL UNIQUE,
                intent INTEGER NOT NULL, roll INTEGER, narration TEXT NOT NULL, input TEXT NOT NULL
            );
            """);
        schema.ExecuteNonQuery();
        tx.Commit();
    }

    public bool Create(string name, int seed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        using var command = Command(null,
            "INSERT INTO player VALUES(1, $name, 10, 0, $seed) ON CONFLICT(id) DO NOTHING",
            ("$name", name.Trim()), ("$seed", seed));
        return command.ExecuteNonQuery() == 1;
    }

    public PlayerView? Player => ReadPlayer(null)?.Player;

    public IReadOnlyList<Turn> Transcript()
    {
        using var command = Command(null, "SELECT sequence, request_id, intent, roll, narration, input FROM turns ORDER BY sequence");
        using var reader = command.ExecuteReader();
        List<Turn> turns = [];
        while (reader.Read())
            turns.Add(ReadTurn(reader));
        return turns;
    }

    public Turn Execute(Guid requestId, Intent intent, string input = "")
    {
        using var tx = connection.BeginTransaction(deferred: false);
        using (var prior = Command(tx,
            "SELECT sequence, request_id, intent, roll, narration, input FROM turns WHERE request_id = $id",
            ("$id", requestId.ToString("D"))))
        using (var reader = prior.ExecuteReader())
        {
            if (reader.Read())
            {
                var turn = ReadTurn(reader);
                if (turn.Intent != intent || turn.Input != input)
                    throw new InvalidOperationException("This request ID belongs to another action.");
                return turn;
            }
        }

        var (player, seed) = ReadPlayer(tx) ?? throw new InvalidOperationException("Create a character first.");
        using var sequence = Command(tx, "SELECT COALESCE(MAX(sequence),0) + 1 FROM turns");
        var resolution = DemoRules.Resolve(player, seed, (long)sequence.ExecuteScalar()!, requestId, intent);
        var result = resolution.Turn with { Input = input };
        using var insert = Command(tx, "INSERT INTO turns VALUES($seq,$id,$intent,$roll,$text,$input)",
            ("$seq", result.Sequence), ("$id", requestId.ToString("D")), ("$intent", (int)intent),
            ("$roll", (object?)result.Roll ?? DBNull.Value), ("$text", result.Narration), ("$input", input));
        insert.ExecuteNonQuery();
        using var update = Command(tx, "UPDATE player SET has_key = $key WHERE id = 1",
            ("$key", resolution.Player.HasKey));
        update.ExecuteNonQuery();
        tx.Commit();
        return result;
    }

    private (PlayerView Player, int Seed)? ReadPlayer(SqliteTransaction? tx)
    {
        using var command = Command(tx, "SELECT name, hp, has_key, seed FROM player WHERE id = 1");
        using var reader = command.ExecuteReader();
        return reader.Read() ? (new(reader.GetString(0), reader.GetInt32(1), reader.GetBoolean(2)), reader.GetInt32(3)) : null;
    }

    private static Turn ReadTurn(SqliteDataReader reader) =>
        new(Guid.Parse(reader.GetString(1)), reader.GetInt64(0), (Intent)reader.GetInt32(2),
            reader.IsDBNull(3) ? null : reader.GetInt32(3), reader.GetString(4), reader.GetString(5));

    private SqliteCommand Command(SqliteTransaction? tx, string sql, params (string Name, object Value)[] values)
    {
        var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = sql;
        foreach (var (name, value) in values)
            command.Parameters.AddWithValue(name, value);
        return command;
    }

    public void Dispose() => connection.Dispose();
}
