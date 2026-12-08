## Pattern

Turn a movement rule into a distance, then compare the time you have with that distance.

## Key insight

With diagonal moves, one second can close a gap in both directions at once. So the larger of the two gaps sets the fewest seconds needed. The only other catch is a walker that starts on its target: it must move every second, so it cannot spend exactly one second there.

## Questions that lead there

1. How far apart are the start and the target, horizontally and vertically?
2. If a move can go diagonally, what does one diagonal move do to both gaps?
3. How many moves does it take to close the larger gap?
4. If you have spare seconds, can you use them up, and how?
5. What happens if the start and the target are the same cell and you have exactly one second?

## Traps

- **Using straight-line distance.** Ask: "Can one diagonal move cover both gaps in one second?" Let them run `diagonal-exact`.
- **Adding the two gaps.** Ask: "Does a diagonal move count as one move or two?" Let them run `diagonal-pair`.
- **Leaving the gaps signed.** Ask: "What if the target is below and left of the start?" Let them run `target-up-left`.
- **Forgetting the walker must move.** Ask: "Can the walker stay where it is for a second?" Let them run `same-cell-one`.

## Prerequisites

- Absolute values of differences.
- Reasoning about how far one move can reach in each direction.
