## Pattern

Turn a movement rule into a distance, then compare the time you have with that distance.

## Key insight

A diagonal move closes a unit of both gaps at once, so the larger gap sets the fewest seconds needed. Any move can also be made in two seconds, so spare seconds can be used up. The one exception is a walker that starts on its target with exactly one second: it has to leave.

## Questions that lead there

1. Show `question`. Where can the walker be after one second? Can it still be on the start?
2. Show `every-cell`, then step through it. Why does the start go white, and then blue again?
3. What shape do the blue cells make after two seconds? After ten?
4. How many cells would we track for a billion seconds?
5. So how can we tell whether the target is in the square without walking? Show `two-gaps` up to the x gap. How many seconds does that gap need at least?
6. Show the y gap. Does it add any seconds? Then show the route.
7. What if the walker has one second more than it needs? Show `spare-second`, then step through it.
8. When is there no move to split? Show `same-cell`, one second first, then two and three.
9. What about zero seconds?

## Traps

- **Forgetting the walker must move.** Ask: "Can the walker stay where it is for a second?" Let them run `same-cell-one`.
- **Adding the two gaps.** Ask: "Does a diagonal move count as one move or two?" Let them run `diagonal-pair`.
- **Using the straight-line distance.** Ask: "How far can one diagonal move take the walker in each direction?" Let them run `diagonal-exact`.
- **Leaving the gaps signed.** Ask: "What if the target is below and left of the start?" Let them run `target-up-left`.

## Prerequisites

- Absolute values of differences.
- Coordinates on a grid, with x across and y up.
