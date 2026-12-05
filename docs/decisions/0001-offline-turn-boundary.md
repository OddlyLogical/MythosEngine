# ADR 0001 · Offline turn boundary

Accepted for the initial slice. Use Microsoft.Data.Sqlite with explicit SQL and an immediate transaction around lookup, deterministic resolution and append. Commands carry a request ID, and an existing ID can only replay the same action. The event log serves as transcript and the small character projection is updated in the same transaction. A stable hash of world seed and committed sequence reproduces demo rolls. Never use model-provided rolls.

Use a replaceable text interpreter returning a finite intent. Context passed to the interpreter is player-visible. As features grow, add explicit world and branch IDs, committed proposal schemas, version checks and actor-scoped views before enabling autonomous agents. Keep promotion and normal play as separate authorized commands.
