## Pattern

A sequence of placements and removals checked in one pass, where the most recent item is always the one that can leave next.

## Key insight

Only the top value can leave. So when the top value is the one wanted next, removing it right away is never a mistake. A value held underneath can only leave after everything above it has gone.

## Questions that lead there

1. Which value can leave the stack next, at any moment?
2. If the top is the value wanted next, what is there to gain by waiting?
3. What happens to the values under the top when you keep the top in place?
4. When the top is not the value wanted next, what does that tell you?
5. What single condition must hold at the very end?

## Traps

- **Removing only once per placement.** Ask: "What if the value under the one you just removed is due too?" Let them run `trap-one-pop`.
- **Treating the lists as a subsequence.** Ask whether a value can wait underneath while later values come and go. Let them run `trap-subsequence`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running list that grows and shrinks at one end.
