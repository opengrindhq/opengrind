## Pattern

Sorted data lets one comparison rule out a whole block of positions at once.

## Key insight

Comparing the middle value with the target tells you which half can hold the target. The other half can go, so every look halves the work.

## Questions that lead there

1. If you check one position and it is too small, where else can the target be?
2. How many looks does a front-to-back scan take for 10,000 values in the worst case?
3. If you could pick the position to check, which one removes the most candidates?
4. After one look, what shape is the range that still needs checking?
5. When does the search have to stop?

## Traps

- **Checking only the middle.** Ask: "What if the target is the first value?" Let them run `first-element`.
- **Stopping one position early.** Ask: "What happens when one position is left?" Let them run `single-hit`.
- **Missing a target at the very end.** Ask what the loop does with the last position. Let them run `last-element`.

## Prerequisites

- Arrays and index arithmetic.
- Reading a loop invariant: what is still true at the top of each loop.
