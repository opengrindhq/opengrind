## Pattern

A window that slides along the key and stays valid, so every position is visited a fixed number of times.

## Key insight

A stretch can be made into a run of one letter with at most `k` changes exactly when the other letter appears at most `k` times in it. So a stretch is valid when its `T` count or its `F` count is at most `k`. Grow a window one answer at a time, and shrink it from the left only while both letters are above `k`. Each answer enters once and leaves at most once, so the whole key takes one pass.

## Questions that lead there

1. Pick a letter, say `T`. Which answers in a stretch must change to make it all `T`?
2. Suppose a stretch has three `F`'s and you may change two. Can it become all `T`? All `F`?
3. If a longer stretch is valid, is every shorter stretch inside it valid too?
4. When a window becomes invalid, which answer should leave it?
5. Does the window ever need to move its right end backwards?
6. How many times can the left end move in total?

## Traps

- **Only turning F into T.** Ask: "Could the best run be a run of F's? Which change would make it?" Let them run `f-run-trap`.
- **Restarting the window.** Ask: "When the window breaks, which stretches did you just throw away?" Let them run `restart-trap`.

## Prerequisites

- Counting letters in a window, and updating the counts when a letter enters or leaves.
- Two indices moving along an array, with the left one never moving back.
- Why a valid stretch stays valid when it is made shorter.
