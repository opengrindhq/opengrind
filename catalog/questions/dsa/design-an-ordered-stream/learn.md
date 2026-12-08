## Pattern

Hold back values that arrive early, and release them the moment the next id in line is ready.

## Key insight

Only one thing matters at any time: the next id the stream is waiting for. Values that arrive out of turn can wait where they are, found by their id. An insert can only make the run starting at that id ready, so the stream never needs to look anywhere else.

## Questions that lead there

1. When a value arrives early, where should it wait?
2. What does the stream need to know to decide whether to release anything?
3. After one insert, which values can newly go out?
4. How do you find those values quickly, from their ids?
5. How do you make sure each value goes out exactly once?
6. What does the stream return when nothing new is ready?

## Traps

- **Handing out values again.** Ask: "Should a value that went out earlier appear on a later call?" Let them run `increasing-run`.
- **Releasing only one value.** Ask: "Can one insert make several values ready?" Let them run `gap-then-flood`.
- **Missing the empty answer.** Ask: "What should the call return when the new value is not next?" Let them run `reverse-four`.

## Prerequisites

- Arrays indexed by id, and a class with state between calls.
- Reasoning about what changes after each insert.
