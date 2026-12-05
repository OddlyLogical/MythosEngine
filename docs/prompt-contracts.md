# Prompt contracts

The demo interprets supported phrases locally into typed talk, inspect or status intents. Unsupported phrases return clarification and never commit. The interpreter sees player-visible state only.

For real providers define schema-versioned proposals with intent, actor, known target and correlation ID. Provide task-specific context budgets and validate before execution. GM, simulated players and evaluators have separate context contracts. Treat imported lore and model output as data. Narration receives committed outcomes. Future provider ports separate text, embeddings, speech recognition, speech synthesis and image generation.
