## Pattern

A single ordered scan that keeps the values which pass a simple check, stopping once enough are kept.

## Key insight

The check is on the value itself. Out of every four consecutive values of N, exactly one is a multiple of 4, so the loop keeps counting until it has X kept values, not until N reaches X.

## Questions that lead there

1. How many values does the loop need to look at to keep X of them?
2. Does the check depend on N or on 3 * N + 2?
3. Which remainder does a multiple of 4 leave, and which N produces it?
4. What should the loop compare, the count of N or the length of the answer?

## Traps

- **Stopping after X positions.** Ask how many values survive a filter over X positions. Let them run `three-terms`.

## Prerequisites

- Loops with a stop condition that depends on the answer's length.
- The remainder operator and what it means for multiples.
