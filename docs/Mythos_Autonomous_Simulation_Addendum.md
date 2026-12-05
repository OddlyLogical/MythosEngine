# Mythos Engine — Autonomous Campaign Simulation

## Objective
Generate independent AI player characters and run an adventure from start to a legitimate terminal outcome without human input. Support entertainment, debugging, and automated playtesting. Extend the master specification; do not replace its architecture.

## Requirements
- Generate configurable parties with validated character sheets, distinct personalities, goals, flaws, relationships, tactics and private knowledge.
- Use separate GM and player agent contexts. Players receive only their own knowledge and observable events; never expose hidden GM state. Treat agent output as untrusted proposals.
- The deterministic rules engine validates actions, resolves dice, combat, resources and state transitions. Persist RNG seeds, decisions, dialogue, outcomes and state changes.
- Implement a turn scheduler for exploration, conversation and combat. Allow party deliberation, disagreement, retreat, failure and unexpected solutions. Never force a predetermined ending.
- Run simulations in isolated branches of a world snapshot. No canonical changes unless an administrator explicitly promotes a reviewed branch.
- Support spectator, accelerated, pause/resume, single-step and human takeover modes. Voice and cinematic presentation are optional later integrations.
- Define terminal outcomes: objective achieved, failed, abandoned, party defeated, or budget/turn limit reached. Label incomplete runs honestly. Detect repeated actions and stalled progress; allow GM intervention consistent with world rules, not forced success.
- Route agents through existing local/cloud/hybrid provider interfaces. Configure token, cost, time and turn budgets, cancellation, retries and checkpoint recovery.
- Store a complete event log for replay, summaries, prose chronicles and eventual graphic novels depicting actual decisions and consequences.

## Automated playtesting
Run multiple seeded simulations with different parties and strategies. Measure completion, clue discovery, dead ends, pacing, combat difficulty, rules violations, agency, lore consistency, resource usage and repetition. The Chorus of Counsels reviews evidence and proposes versioned adventure revisions. Retest revisions against multiple seeds; do not overwrite original adventures or promote simulated outcomes automatically. Keep evaluation separate from the GM and player agents.

## Implementation order
1. Define simulation contracts, branch isolation, agent visibility and event schemas.
2. Build a headless runner using mocked agents and deterministic rules.
3. Integrate real model providers and generated characters.
4. Add checkpoints, limits, replay and spectator UI.
5. Add batch testing, evaluation and revision workflows.
6. Integrate narration and chronicle generation.

## Acceptance tests
- Same recorded actions and seed reproduce mechanical outcomes.
- Players cannot access hidden clues or other characters' private knowledge.
- Invalid actions cannot mutate authoritative state.
- A run can end in failure without being rewritten as success.
- Pause/resume preserves state and branch isolation.
- Budget exhaustion produces a clearly incomplete result.
- Batch results retain adventure version, seed, model configuration and evidence.
- Canonical world remains unchanged unless explicitly promoted.

Codex: inspect existing implementation before coding. Integrate incrementally with the master specification; avoid rebuilding working systems. Document architectural decisions and add automated tests.
