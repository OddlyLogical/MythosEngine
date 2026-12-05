# Development roadmap

| Phase | Scope and acceptance gate |
| --- | --- |
| M0 | Preserve specifications, establish a .NET 10 solution, ADRs and offline fixture with replaceable interpreter. |
| M1 | One original room and NPC, one PC, text actions, deterministic check, HP and inventory queries, SQLite restart and transcript. Gate on replay, atomic commit and idempotency. The scripted fixture ships first. Optional Ollama and broader natural input are follow-up slices. |
| M2 | Ruleset version, character drafts and confirmation, progression, encounters and combat resources, actor knowledge, retrieval, and audited thread/admin controls. Gate on invalid actions, spoiler isolation, inactive-thread exclusion and resume. Design simulation contracts, branch isolation, actor visibility and event schemas here, then exercise a headless scheduler with mocked agents. |
| M3 | Versioned module schema and Chorus specialists, including rules, playtest, art and optional music. Build The Last Remembrance benchmark with redundant clues and meaningful failures. Add bounded critique, approval and GM/player exports. Integrate real providers and generated parties into simulation. Add checkpoints, budgets, replay, spectator and takeover before batch evaluation. Retain evidence, version revisions and rerun seeds. |
| M4 | Explicit calendars, scheduled previewable simulation, causal evidence, factions, histories, cultural accounts, divinity and optional metaphysical effects. Test reproducibility, protected canon and reviewed branch promotion. Prior campaigns can affect later ones. |
| M5 | Voice, accessible web UI, structured maps, consistent portraits and optional external soundtrack links with GM playback control. Keep text fallback and offline functionality. |
| M6 | Factual chronicles and optional illustrated PDF/CBZ/HTML editions. Preserve actual decisions and distinguish dramatized narration. Support page review and regeneration. |
| M7 | External solo and party play in selectable universes, intersecting storylines, and a visible human-control indicator. Also covers plugin SDK, advanced simulation, performance and distribution. |

## Shared-universe acceptance

1. Two remote players can select an available universe and starting location, play independently, and choose to form a party.
2. Separate groups in the same universe can encounter one another or see the recorded consequences of earlier play. Parallel private universes and simulation branches stay isolated unless explicitly promoted.
3. A character encountered as an NPC visibly says **Human player** while a human controls them. The indicator updates on handoff and exposes no account information or private character knowledge.

## Open decisions

The offline M1 slice is runnable and verified. The next implementation increment is an optional Ollama interpreter behind the same typed contract, followed by branch IDs and actor-scoped views before the headless simulation runner.

Rules edition and licensed sources, model benchmarks, long-term UI and media hardware, cloud budget, simulation granularity and public distribution/license remain open. The demo uses original fantasy and generic d20 checks. No commercial setting data is bundled.
