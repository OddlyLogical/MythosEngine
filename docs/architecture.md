# Mythos Engine architecture

The three supplied specifications are preserved in this directory. The autonomous simulation addendum extends the same world and turn architecture. No Mythos checkout was found in the inspected repositories. DungeonForge AI remains a separate adventure authoring project. A future bridge can exchange reviewed, versioned module files without sharing a database.

The Windows development machine has .NET 10.0.403, about 16 GB RAM, and a GTX 1080. The first demo needs only the SDK and SQLite. Select and benchmark any model on the target machine before recommending it.

## Module boundaries

- Core owns typed commands, rules, outcomes, and the replaceable text interpretation port. It has no dependencies on SQLite, AI SDKs, or UI.
- The CLI hosts the offline fixture, text entry, and the SQLite adapter. Extract a persistence project when a second host needs the adapter. Application, World, Adventures, GameMaster, AI, and Media are future boundaries within the modular monolith.
- Canonical storage owns committed facts. Text models can propose actions or narrate a committed result. Keep provider-specific types outside Core. Offline is the default. Add provider capability discovery, structured schema repair, bounded retries/timeouts, and opt-in budgeted hybrid/cloud routing after an Ollama adapter and benchmarks.
- Resolve a player command against filtered context, validate permissions and rules, commit events and projections together, then narrate. Queries do not mutate the world. Retry a committed command using its recorded result.
- Define actor-scoped knowledge and thread eligibility before retrieval or summarization. Keep raw events authoritative, distinguish rumor from truth, keep NPC and player context separate, and record administrative changes. Versioned migrations and backup/restore come before general campaign data.

## Autonomous campaign simulation

Use the same deterministic rules and event protocol as human play. Generate and validate a party, fork a snapshot into an isolated simulation branch, and give each agent an actor-scoped view. A scheduler owns turn order and budgets across exploration, conversation, and combat. It records action proposals, accepted dialogue, rolls and consequences and can pause, single-step, resume or transfer control to a human. It detects repeated actions and progress stalls and permits rules-valid GM interventions.

Terminal results are achieved, failed, abandoned, defeated, or incomplete due to a budget or turn limit. Keep canonical world unchanged unless an administrator explicitly promotes a reviewed branch. Batch evaluation reads logs separately from GM and player agents, reports evidence against the adventure version, seed and model settings, and feeds versioned Chorus revisions. Retest against multiple seeds. Chronicles and comics derive from recorded outcomes.

## Future shared-universe play

Let external human players join any universe they have access to, choose a starting location within it, and play alone or form a party. Keep player identity, character identity, and control of a character separate. A character encountered as an NPC can be controlled by a remote human. Show a visible **Human player** badge with an accessible text label wherever the current controller is relevant in a scene. Show controller type without revealing the person's account identity, private knowledge, or whether their character is pursuing a hidden objective.

Separate parties can pursue stories in the same universe. Their storylines can intersect when their locations and timelines overlap, or through consequences such as a settlement changing hands before another party arrives. Resolve intersections against the universe's committed history and current state. Do not merge private branches automatically or narrate unapproved actions for another player. Record control changes and shared consequences as events. If two parties act on the same world state concurrently, validate both against the committed state before revealing the result to either party.
