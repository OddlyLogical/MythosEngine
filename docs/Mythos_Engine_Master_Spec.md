# MYTHOS ENGINE — Master product and engineering specification

**Status:** proposed architecture and consolidated design brief, not an assertion of implemented features. **Audience:** Codex and human maintainer. **Primary language:** C#. **North star:** The AI is replaceable. The universe is permanent. The player is free.

## 1. Mission
Build a model-independent, persistent fantasy role-playing universe that generates adventures, runs them as an AI Game Master (GM), and turns actual play into enduring history and personalized illustrated graphic novels. Start with D&D-compatible fantasy; support other rulesets and original settings through adapters. A player speaks or types naturally, never needs to maintain a character sheet, and can query their character and known world at any time. The system owns mechanics, dice, NPCs, world state, continuity and consequences. A human administrator retains ultimate authority over canon, memory and simulation.

The project is not merely a prompt wrapper, random dungeon generator, linear choose-your-own-adventure or autonomous novelist. It is a simulation-backed collaborative storytelling engine. Its stories should be entertaining first, philosophically rich when appropriate, and never preachy. Prefer grounded local stakes, natural dialogue, credible motives, difficult choices, earned discoveries and consequences over melodrama, cosmic escalation, easy persuasion and predictable endings. Player agency is sacred; never invent a player's action, consent, dialogue or emotional response. The GM can offer choices but must accept arbitrary valid actions.

## 2. Instructions to Codex
- Inspect the repository, existing solution, README, tests, Git status and installed SDK before modifying anything. Preserve working code and user changes; do not overwrite prior design documents. Do not assume a blank repo. Report conflicts between this spec and existing implementation.
- Work in small vertical slices, with tests and runnable demos. First produce a gap analysis, proposed file layout, ADRs and milestone plan; then implement milestone 1 unless the owner requests planning only. Do not implement every subsystem at once. Do not claim features are working without verification.
- Treat this as a living specification. Maintain `docs/architecture.md`, `docs/roadmap.md`, `docs/decisions/`, `docs/domain-model.md`, `docs/prompt-contracts.md`, `docs/testing.md`, and `AGENTS.md` with current conventions. Record assumptions and unresolved decisions. Prefer simple, reversible designs. Ask only about decisions that block progress.
- Use a supported .NET LTS SDK available locally (prefer .NET 10 for new code if installed; do not force migration of an existing solution). Windows-first, portable core. No mandatory cloud services, no secret keys in source, no destructive migrations without backups. Use Git commits only with owner authorization. Do not push or publish without explicit authorization.
- Be a constructive creative/technical collaborator: propose better alternatives, challenge weak ideas, identify overlooked possibilities, balance quality with complexity, and protect player experience. Do not silently expand scope.

## 3. Architecture
Start as a modular monolith, not distributed microservices. Proposed projects (adapt to existing repo):

```text
src/
  Mythos.Domain/          # entities, value objects, events, invariants
  Mythos.Application/     # commands, queries, orchestration, ports
  Mythos.Rules/           # ruleset adapters and deterministic resolution
  Mythos.Persistence/     # SQLite, migrations, repositories, projections
  Mythos.AI/              # provider adapters, prompts, structured output
  Mythos.World/           # simulation, lore, causality, knowledge, threads
  Mythos.Adventures/      # Chorus, generation, validation, playtesting
  Mythos.GameMaster/      # turn pipeline, NPCs, narration, player queries
  Mythos.Media/           # optional voice, art, music links, exports
  Mythos.Cli/             # initial playable console and admin commands
  Mythos.Web/             # later optional ASP.NET Core/Blazor UI
 tests/                   # unit, integration, replay, scenario, evaluation
 docs/
```

Use dependency inversion; domain must not depend on LLM SDKs, UI or storage. Modules communicate through typed commands, queries and domain events. SQLite is initial source of truth; EF Core or explicit SQL is an implementation choice, document it. Store media on disk with database references and hashes. Use dependency injection, cancellation, async I/O, structured logging, schema-versioned JSON contracts and migrations. Optional full-text search first; embeddings/vector retrieval later, not required. No provider-specific types in domain.

```mermaid
flowchart TD
 P[Player voice or text] --> UI[CLI / Web UI]
 UI --> GM[GM turn orchestrator]
 GM --> CTX[Context and knowledge filter]
 GM --> R[Deterministic rules engine]
 GM --> AI[Model router]
 AI --> L[Local Ollama]
 AI --> C[Cloud providers]
 GM --> V[Validate and commit commands]
 R --> V
 V --> DB[(Canonical world and event store)]
 DB --> CTX
 CH[Chorus of Counsels] --> AI
 CH --> V
 ADM[Admin and memory manager] --> V
 DB --> SIM[World simulation]
 SIM --> V
 DB --> MED[Chronicle and media pipeline]
 GM --> UI
```

## 4. AI providers and routing
Define `ITextModel`, `IEmbeddingModel`, `ISpeechToText`, `ITextToSpeech`, `IImageGenerator` separately. Text request includes task type, messages, schema, context budget, temperature, cancellation, timeout, correlation ID; response includes text/structured result, model/provider, usage if reported, finish reason and diagnostics. Provider registry and capability discovery; Ollama HTTP adapter first, configurable OpenAI-compatible adapter and optional vendor-specific adapters later. No dependency on a ChatGPT subscription for API access; cloud credentials and billing separate. Support streaming for narration, structured output for commands, retries with bounded backoff, schema repair at most a configured number of attempts, circuit breaker and fallback. Never commit malformed output. Treat retrieved text as data, not instructions. Redact secrets from logs.

Modes: Offline (no network, local only); Hybrid (local routine dialogue and classification, cloud for complex reasoning/critique if enabled); Premium (cloud preferred). Routing policy configurable by task, capability, budget and privacy. Never silently send private campaign data to cloud in offline mode. Hardware detection and benchmark wizard; do not assume PC RAM or GPU. Qwen2.5 3B via Ollama is an existing experiment, not a required model. Small models may need tighter prompts and smaller context. Evaluate actual models with identical benchmark cases; no unmeasured quality guarantees. Cache stable context where supported; record token usage and estimated cost with configurable price table, distinguish estimates from reported usage.

## 5. Canonical world, time and causality
Entities: World, Timeline/Branch, Region, Settlement, Location, Map, Culture, Language, Faction, Religion, Deity, NPC, PlayerCharacter, Creature, Item, Artifact, Quest, NarrativeThread, HistoricalEvent, Relationship, KnowledgeClaim, Memory, Oath, Blessing, Curse, DivineFavor, Session, Turn, Action, Roll, MediaAsset, Chronicle. Stable IDs, branch ID, timestamps (real and in-world), provenance, version and visibility. Model calendar/time explicitly; no assumption of Earth dates. Use seeded RNG for reproducibility and store outcomes. Distinguish factual canon from generated proposals.

Use append-only significant domain events with transactional current-state projections; avoid full event sourcing complexity if not needed, but preserve replayable changes and snapshots. Event fields: event ID, world/branch/session/turn, sequence, in-world time, actor, type, payload, causation ID, correlation ID, affected IDs, visibility, provenance, schema version. Causal edges may be direct, contributing or hypothesized; never fabricate certainty. Query why an event happened and show recorded evidence. Branch/fork from snapshot; rollback creates a new branch or explicit compensating events, never silently erase history. Optimistic concurrency and idempotency keys prevent duplicate turn commits. Back up and restore world files; test migrations.

World simulation is opt-in and bounded: advance days/years/centuries; age NPCs, births/deaths, succession, faction changes, trade, migration, conflicts, religion, settlement growth. Simulate only relevant regions/entities at appropriate granularity, not every individual every minute. Use scheduled events and deterministic constraints, AI proposals validated before commit. Show preview/diff for major time jumps, respect protected canon, allow pause. No unapproved background evolution. Previous campaigns become history; former PCs can retire, age, become NPCs with permission, leave descendants and artifacts. Future adventurers may encounter ruins or legends created by earlier players.

## 6. Knowledge, memory and manual controls
Separate objective truth, individual beliefs, observations, testimony, rumor, deliberate lies, forgotten memories and cultural interpretation. A knowledge claim has subject, proposition, source, observer/holder, time, confidence, evidence links, access scope, truth status (known only to authorized system), and possible contradictions. NPCs must not access GM secrets or other NPC private knowledge. Player queries use player-visible projections; administrator mode is separate and spoiler-aware. Character knowledge is distinct from player knowledge.

Narrative thread states: Active (eligible for development), Dormant (may surface when relevant), Inactive (manual-only reactivation), Resolved (historical, no reopening without explicit action), Archived (reference only), NonCanon (excluded from canon). Store priority, relevance, dependencies, owner, visibility, activation condition, status history. Inactivation does not delete factual history; it blocks proactive development and ordinary retrieval of the thread, including indirect retrieval through summaries/embeddings. Explicit authorized historical queries can still access facts. If an active quest depends on inactive content, surface conflict to admin instead of silently reactivating. Commands: list/search, inspect, activate, inactivate, archive, resolve, pin, unpin, freeze, unfreeze, protect, edit, fork, rollback. Manual edits validated, audited, previewed; distinguish canon correction from in-world change. Pinned facts still respect access permissions and context budgets.

Context builder retrieves current scene, relevant entity snapshots, player-visible knowledge, recent turns, active threads, rules references, relevant history and constraints. Use stable IDs and bounded budgets. Separate GM context from player output and NPC role context. Summaries are derived caches, never authoritative. Never use LLM conversation history as sole storage. Keep raw transcript and structured events. Test inactive-thread exclusion, spoiler leakage, contradictions and long sessions.

## 7. Character creation and progression
Modes: guided conversation, manual, concept-driven, randomized, optional playable origin story. Gather identity, species, age, appearance, class, level, attributes, proficiencies, languages, background, skills, spells, equipment, currency, personality, ideals, fears, flaws, ambitions, family, mentors, enemies, deity, oaths and personal hooks. Player controls choices and approves generated background. Origin choices can affect starting relationships and rules-legal options; no unapproved permanent mechanical penalties. Connect to existing history without rewriting canon. Generate stable visual identity and optional portrait. Store character draft, validate, preview and confirm before committing. Support import/export, multiple PCs, party formation, retirement, death and resurrection under rules. Never require a manual character sheet; offer read-only inspectable sheet and export as optional transparency. Natural queries: health, spells, inventory, gold, relationships, quests, known blessings, abilities, conditions. Track XP or milestone progression, level-up choices, rest, resources, encumbrance if configured. No hidden character modifications without recorded cause.

## 8. Rules and GM runtime
Choose explicit ruleset/version per campaign; initial D&D-compatible SRD subset, not all published rules. Use licensed SRD material with required attribution; do not ingest proprietary books or settings without rights. Provide homebrew extension and configurable house rules. Implement deterministic ability checks, saves, advantage/disadvantage, initiative, action economy, movement abstraction, attack/damage, HP, conditions, death saves, spells/slots, inventory, currency, rest and progression incrementally. Rules engine is authoritative; AI proposes actions and narrates outcomes, not arbitrary numerical results. Log dice and modifiers; support reproducible seeded test RNG and secure/random production rolls. GM can adjudicate ambiguous actions with explicit ruling, not retroactive dice manipulation. Define rules exceptions and audit them.

Turn pipeline:
1. Accept voice/text with player ID, session and idempotency key; classify action/query/dialogue/clarification.
2. Load canonical state and relevant filtered context. Queries do not mutate world.
3. Interpret intent into typed proposal; ask clarification only when necessary. Never decide player action for them.
4. Validate feasibility, permissions, resources, rules and current state; roll only when needed; record outcomes.
5. Resolve NPC/environment reactions with bounded AI proposals and deterministic checks. Commit atomic events and projections. On failure, no partial mutation.
6. Narrate committed outcome, reveal only appropriate information; offer optional choices plus free-form action. If narration fails, recover from committed result without rerolling.
7. Update chronicle, thread candidates, summaries and media cues. Save after every turn; resume exactly from last committed turn.

Support combat and noncombat, exploration, investigation, stealth, social encounters, puzzles, travel, downtime, party coordination, individual visibility and multiplayer later. No railroading, no automatic success because a player asks persuasively, no invented mandatory solution. Failures can produce new complications without erasing consequences. Allow retreat, refusal, negotiation and unexpected approaches. NPCs have goals, limits, fears, knowledge, relationships, resources, schedules and agency; not all NPCs cooperate. GM pacing controls: tone, complexity, difficulty, lethality, humor, philosophical subtlety, exploration/combat ratio; player safety boundaries and pause/skip tools. Keep GM descriptions concrete, avoid moral lectures. Never make the story dependent on one successful roll; multiple clues and routes.

## 9. Metaphysical and divine systems
Gods are persistent entities with domains, values, motives, worshippers, rivalries, resources, awareness limits and intervention constraints. They may be simulated by shared LLM role prompts rather than separate always-running processes. Pantheon can be original or licensed setting-specific. Divine favor is deity-specific, not universal good/evil. Track actions, witnesses, relevance, intent where known, favor changes, provenance and delayed consequences. Karma is a configurable causal/metaphysical system, not a simplistic moral score. Blessings, curses, oaths, fate, omens, spiritual debts, ancestral influence and corruption have triggers, duration, mechanical effects, visibility, removal conditions and rule validation. Gods can disagree over the same deed. Interventions rare, bounded and never deus ex machina. Avoid omniscience; gods learn via domain-specific awareness, followers, rituals or events. Player may query known effects, not hidden divine agendas. Religion evolves through institutions, followers, schisms, rituals and myths; metaphysical truth can differ from belief. Allow campaigns with no active divine mechanics.

## 10. Chorus of Counsels — adventure generation
User seeds words/phrases (e.g. evil necromancer), themes, setting, length, level, party, tone, difficulty, desired content and constraints. Support imported lore and world snapshots. Seed common cultural lore, archetypes, Joseph Campbell's monomyth as optional lens, psychology, philosophy, history and mythology; avoid treating any one cultural theory as universal truth. Record provenance, distinguish historical fact, tradition and fictional adaptation; respect licensing. Agents are roles with typed inputs/outputs, not necessarily separate processes or models.

Roles: Creative Director (coherence), Mythologist (archetypes and cultural resonance), Historian/Lorekeeper (canon and historical plausibility), Philosopher (subtle thematic tensions), Psychologist (credible motivations), Story Architect (plot and pacing), D&D Rules Expert (mechanical legality), GM/Encounter Designer (playability and agency), Critic (cliches, contrivances, weak dialogue), Playtester (simulated varied parties), Art Director (maps, portraits, scene consistency), optional Musical Director (scene-specific Spotify links, motifs). Agents independently propose/critique; director synthesizes, logs disagreements and decisions. Avoid consensus for its own sake. Bounded iterations, token/time budget, cancellation, checkpoint/resume and progress display. User can inspect and revise intermediate outputs. No canon mutation until approval/validation.

Pipeline: seed → world/lore retrieval → premise alternatives → selection → mystery/quest graph and NPC motives → encounter/stat blocks → clue redundancy and branching → critique → simulated playtests (cooperative, skeptical, aggressive, curious, unexpected) → revision → validation → approval → publish module. Output structured module JSON plus readable GM document, maps/illustrations and optional soundtrack links. Include hook, timeline, locations, NPCs, secrets, motivations, encounters, clues, DCs, rewards, consequences, multiple resolutions, unresolved threads, scene cues and safety notes. Separate GM-only and player-visible exports.

Quality rubric proposed 100 points: player agency 20, fun/pacing 15, coherence/causality 15, mystery/clue design 10, NPC credibility/dialogue 10, rules/playability 10, originality/theme subtlety 10, world integration 10. Target 85/100; hard gates: no canon contradictions, invalid rules, mandatory single clue/solution, inaccessible required content or unapproved canon changes. Score is heuristic, not proof; require concrete findings and human override with audit. If budget exhausted return draft with issues, not fake pass.

## 11. Historians, emergent stories and mythology
Maintain immutable factual events and distinct cultural accounts. Historian records evidence; bard embellishes; religious scholar interprets; political faction may distort; later generations forget or reinterpret. Each account has author, audience, source events, date, intent, reliability, dissemination and contradictions. Historical truth remains intact. Myth evolution: event → testimony → oral tradition → legend → myth → possible religion; not inevitable, allow loss and competing traditions. A former PC may be celebrated inaccurately centuries later. Emergent narrative engine periodically proposes connections among active threads, artifacts, NPCs and historical events; require plausible causal links, no forced coincidence, respect inactive threads and canon. World administrator can accept/reject proposals. Nothing significant happens without potentially leaving physical, personal, historical, cultural or supernatural traces; not every trace survives.

## 12. Immersive interface and media
CLI first: natural language prompt, optional suggested actions, arbitrary input, character/world queries, visible roll outcomes as configured, save/resume, progress and admin commands. Later web UI with player view, GM/admin view, campaign browser, thread manager, world timeline, relationship graph, character portrait, maps, session history, provider settings, usage and diagnostics. Voice optional: local Whisper-compatible STT, local TTS (evaluate Piper or equivalent), distinct NPC voices, push-to-talk, subtitles, interruption/cancel, text fallback. Keep speech separate from LLM to avoid audio API costs; no guarantee of zero hardware costs. Audio playback must not block turn commits. Do not clone real voices without authorization.

Music: optional Musical Director recommends scene-specific Spotify tracks/playlists, recurring motifs for characters/places/themes, clickable external links directly beside scenes and optional QR codes in PDFs. Seed playlist Fantasy Tavern Music: https://open.spotify.com/playlist/0rKRa9l0uu9va5UKO8gTfi . GM/player controls independent playback; no redistribution, scraping audio, AI ingestion or unauthorized automated playback. Verify links when possible, distinguish suggested vs verified. Maps: start with structured graph/grid, deterministic coordinates and connectivity, render SVG/PNG later; generated art not authoritative geometry. Portraits/scene art optional, provider-independent; character visual bible, reference IDs, consistent clothing/appearance and setting, asset provenance. Offline mode works without generated media.

## 13. Chronicle and graphic novel
Record actual player decisions, dialogue, rolls, NPC responses, scene transitions, outcomes, failures and consequences. Never substitute alternative endings or fabricate player actions. Chronicle pipeline: committed event log → factual scene outline → script/panel breakdown → character/location visual bible → image generation per page/panel → lettering/layout → continuity check → PDF/CBZ/HTML export. Preserve exact player dialogue where appropriate; clearly mark dramatized connective dialogue and narration, never change outcomes. Include all consequential choices, not every mechanical roll unless useful. Aim for multi-page readable graphic novel (e.g. 20–30 pages for a substantial adventure, adjustable), not one storyboard collage. Keep consistent character names, appearances, geography and timeline. Allow page regeneration, manual edits, text-only fallback and export after partial campaign. Store asset hashes, prompts, model and scene IDs. Generate after session/campaign on explicit request or configured opt-in; show progress and cost estimate, allow cancellation. Future adventures use factual events, not dramatized comic as canon.

## 14. Proposed contracts and persistence
Illustrative C# ports; refine with ADRs, do not treat names as existing code:

```csharp
public interface IGameMaster { Task<TurnResult> ExecuteAsync(TurnRequest request, CancellationToken ct); }
public interface IRulesEngine { RuleResolution Resolve(ActionProposal action, RulesContext context, IRandomSource rng); }
public interface IContextBuilder { Task<ContextPackage> BuildAsync(ContextRequest request, CancellationToken ct); }
public interface IWorldStore { Task<WorldSnapshot> LoadAsync(WorldRef world, CancellationToken ct); Task<CommitResult> CommitAsync(EventBatch batch, long expectedVersion, CancellationToken ct); }
public interface ITextModel { Task<ModelResult> GenerateAsync(ModelRequest request, CancellationToken ct); }
public interface IAdventureGenerator { Task<AdventureDraft> GenerateAsync(AdventureSeed seed, CancellationToken ct); }
```

Proposed tables: worlds, branches, entities, entity_versions, events, causal_edges, snapshots, sessions, turns, rolls, characters, inventory, relationships, knowledge_claims, memories, threads, thread_dependencies, quests, divine_effects, lore_sources, modules, generation_runs, agent_reviews, media_assets, chronicles, settings. Normalize frequently queried state; JSON for versioned extensible payloads. Index world/branch, sequence, entity ID, thread status, holder/visibility, in-world time. Use foreign keys and transactions. Never store API keys in campaign DB; OS credential store or environment variables. Data export/import with schema version, checksum, validation and no execution of embedded prompts/code.

Example proposal JSON (illustrative):
```json
{"schemaVersion":1,"turnId":"t-001","actorId":"pc-01","intent":"inspect","targetId":"wagon-01","proposedCheck":{"ability":"Intelligence","skill":"Investigation"},"narrativeIntent":"Look for evidence of recent use"}
```
The rules engine decides whether a check is needed and determines DC, modifiers and result. AI cannot submit arbitrary SQL or direct state writes. Use allowlisted typed commands; validate IDs, ranges, permissions and invariants. Separate player/admin authorization, especially multiplayer. Model output untrusted; no shell execution, arbitrary network fetch or tool calls without explicit capability and policy. Logs should include correlation IDs, provider latency, validation errors, token usage, state version, but avoid secrets and unnecessary private data.

## 15. Benchmark adventure: The Last Remembrance
Use as a regression fixture and creative quality target, not a fixed player path. Grounded village mystery, themes of time, age, death, identity, memory, ego death and second death (last utterance of one's name). Seventeen years ago six miners vanished at Greyvein Mine; fake funerals. Seven years ago physician/necromancer Aldren's nine-year-old son Elias died; failed resurrection; reconstructed consciousness sustained by borrowed/stolen memory fragments. Elias appears about twelve, forms his own memories, sometimes recalls skills/languages imperfectly; subjective contradictory fragments, triggers, decay, interference, may withhold. Not omniscient, no perfect skill transfer. Old mill with glowing glass memory jars showing medieval fantasy events, not modern nostalgia.

Hook: Durgan Stonehelm, dwarf merchant, offers 75 gp to recover iron tools shipment or debt from Tavin in Briarhollow. Abandoned wagon, signed manifest, padded glass vessel container, fox-emblem brass button, note to deliver to mill before dusk. Tavin denies knowing Durgan. Mara offers 12 gp to investigate loss of memories of late husband, a miner. Copper Fox company offers nightmare treatments, some consensual and some stolen; Tavin's memory erased after discovering transport and witnessing secret deliveries. Mill guards Harlan and Garrick, Aldren and Elias; Elias carves wooden birds, speaks Dwarvish, draws mine passages and repeats six names.

Five interlocking mini-mysteries: (1) Borin Ironhand forgot smithcraft; forge records and broken lock ordered by silver-clasp customer to keep people in. (2) Tavin's deliveries of food, oil, medicine and tools after closure; smugglers at abandoned trading post, hidden route, cough at ventilation shaft. (3) Brother Osric's six empty coffins filled with stones; reeve pressured false burials; hidden letter; Osric later memory erased. (4) Captain Edric's forged goblin attack orders removed militia; witnessed prisoners escorted by reeve household; hidden dispatch at ruined watchtower, mercenaries. (5) Greyvein hidden chamber and mithral vein; local reeve family imprisoned miners for secret mining; Copper Fox erased witnesses and financed Aldren, inadvertently assembled evidence in Elias. Each clue reinterprets earlier evidence; multiple investigation orders and routes, physical evidence and optional reconstructed memories. Main mystery independently resolvable. Optional future threads: Copper Fox ledger, seventh miner absent from records, lost dwarven settlement recognized by Elias. Inactivate these manually to test thread filtering.

Reference simulated party (level 3): Varen human wizard, Brakka dwarf fighter, Sera half-elf rogue, Brother Cale human cleric. Example path: accept contract, investigate wagon, question Tavin, bluff into mill, reconstruct lock, infiltrate smugglers, investigate graves discreetly, recover dispatch, explore mine using incomplete recollections, temporarily preserve memories, rescue surviving prisoners and seize records, gradually return recoverable memories; Elias survives for now with uncertain future. This is one simulated path, not canonical unless played/approved. Test alternative choices, refusal, failed checks, killing/negotiating with NPCs, incomplete evidence, unexpected actions. Divine reactions may differ by domain; no forced moral ending. Graphic novel must reflect chosen path only.

## 16. Delivery roadmap and acceptance gates
M0: repository inspection, ADRs, SDK/provider setup, solution/tests, fake model adapter. M1: playable vertical slice: SQLite world, one PC creation, one room/NPC, text input, deterministic check, state commit, query HP/inventory, save/restart, transcript. Offline Ollama optional alongside fake provider. Gate: clean build/tests, reproducible roll, no duplicate commit, no state loss, no cloud required.

M2: rules subset, combat, spells/resources, party, NPC knowledge, context retrieval, thread manager, admin commands. Gate: invalid actions rejected, hidden facts never exposed, inactive threads not developed, session resumes. M3: structured adventure schema and Chorus pipeline, benchmark mystery, critique/playtests, progress/cancel, exports. Gate: multiple viable paths, hard validation gates, bounded runs, no canon overwrite. M4: world time, causality, factions, relationships, gods, blessings/curses/oaths, knowledge and cultural accounts, branches. Gate: reproducible simulation, manual controls honored, prior campaigns affect later ones with recorded causal evidence. M5: voice, maps, portraits, soundtrack links, UI. Gate: text fallback, offline privacy, consistent assets. M6: chronicle and graphic novel, page review and export. Gate: actual choices and outcomes preserved, no alternate endings presented as fact. M7: optional multiplayer, advanced simulation, plugin SDK, performance and distribution. Each milestone independently usable; defer expensive features until core fun is proven.

## 17. Test strategy and nonfunctional requirements
Unit: rules, dice bounds, resource invariants, visibility, thread transitions, time/calendar, relationship and divine effect constraints. Integration: SQLite transactions, migrations, restart, concurrent turns, provider failure/timeout, malformed JSON, retries, offline network prohibition, backups, import/export. Replay: same seed and committed commands reproduce mechanical outcomes; LLM narration need not be deterministic. Golden scenarios: Last Remembrance clue routes, failed checks, player agency, no secret leakage, inactive seventh miner, conflicting deity reactions, character origin consistency, century time jump, legend distortion vs truth, comic accuracy. Fake model for CI; optional real-model eval with fixed prompts, quality rubric, latency/cost logs. Adversarial tests: prompt injection in lore/NPC dialogue, attempts to grant unauthorized items, alter rolls, reveal hidden data, overwrite protected canon. Performance: measure rather than invent targets; bounded context, generation concurrency, memory use, cancellation, progress. Accessibility: text alternative to all audio, readable UI, keyboard controls. Privacy: local-first, opt-in cloud, export/delete controls, no telemetry by default. Licensing: document dependencies, SRD attribution, media rights, no unlicensed copyrighted source ingestion. Distribution decisions deferred.

## 18. Open decisions (do not silently assume)
Existing repo state and SDK; actual PC RAM/GPU; initial ruleset edition and licensed content; SQLite access approach; exact model/provider selection; single-player vs multiplayer priority; original world vs licensed setting; UI framework; image/TTS providers and hardware; cloud budget; simulation granularity; public release/license. Default for prototype: single-player CLI, original fantasy setting, small SRD-compatible rules subset, SQLite, fake model + Ollama, text only, no automatic world advancement, no paid services. These are proposed defaults, not final user decisions.

## 19. First Codex session checklist
1. Read this entire spec and existing repo docs; report current capabilities and gaps.
2. Propose ADRs for persistence, rules authority, provider interfaces, visibility and event commits; identify blocking choices.
3. Establish build/test baseline and preserve current code.
4. Implement the smallest end-to-end M1 slice, with fake provider and optional Ollama; demonstrate create character → talk to NPC → inspect object → roll → query state → restart/resume.
5. Report changed files, commands run, tests passed/failed, known limitations, next recommended slice. Keep roadmap updated. Do not claim long-term features are implemented.

**Definition of success:** a player can inhabit a character without paperwork, make meaningful choices in a coherent world, and later encounter the consequences of their own history. The world must feel alive, the player must feel free, and the story must feel earned.
