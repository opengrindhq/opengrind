## Pattern

A single pass over one string, matching a pointer into the other string as it goes.

## Key insight

Each letter of `str2` takes the earliest letter of `str1` that fits, either as it is or one step forward. Taking the earliest fit never leaves less room for the rest than a later one would.

## Questions that lead there

1. Which letters of `str1` could stand in for the first letter of `str2`?
2. If two letters could serve the same letter of the second string, does the choice matter?
3. Could an early match ever make a later match impossible?
4. What does one bump change, and what does it leave alone?
5. What does a bump do to a z?

## Traps

- **Forgetting the wrap.** Ask what a bump from z gives. Let them run `wrap-around-letter`.
- **Ignoring the operation.** Ask what the operation is for. Let them run `bump-needed`.
- **Matching out of order.** Ask whether the second string can be matched in any order. Let them run `order-trap`.
- **Bumping backwards.** Ask whether a bump can turn c into b, or a into z. Let them run `backward-step` and `no-backward-wrap`.

## Prerequisites

- Checking for a subsequence with a pointer into each string.
- Letters as numbers, and the wrap-around from `z` back to `a`.
