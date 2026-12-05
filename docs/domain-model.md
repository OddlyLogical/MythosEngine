# Domain model

The demo has one SQLite world file, one player character, one scene and one NPC. Character state holds name, HP and key discovery. Turn events hold request ID, committed sequence, intent, roll and narration with the seed stored in the world. The scene exposes the same information to a human or the fixture interpreter.

Later model stable IDs for world, branch, location, entity, session and turn. Track event provenance, visibility, real and world time and causal edges. Model claims by holder, source and confidence separately from facts. Threads retain status history and gate retrieval. Filesystem media references carry hashes and provenance.
