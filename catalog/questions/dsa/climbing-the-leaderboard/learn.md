## Pattern

Two sorted lists walked together in one direction, with a cut point that only moves one way.

## Key insight

Game scores rise, so the number of different board scores above them can only fall. Once a board entry is at or below the current score, it can never count as higher again. So one pointer over the sorted board is enough, and the rank is read straight off where it stops.

## Questions that lead there

1. For one game score, how would you count the board scores above it?
2. If you do that for every round, how much work is that in total?
3. As the game score rises, does that count go up or down?
4. Once a board entry is at or below a score, can it ever count as higher for a bigger score?
5. So where should the cut point start, and which way should it move?
6. What does the cut point tell you about the rank?

## Traps

- **Counting repeats.** Ask whether two players sharing the top score take two places. Let them run `tie-top-trap`.
- **Ties ranking below.** Ask what rank a score equal to a board entry should get. Let them run `equal-score-trap`.
- **Forgetting to drop repeats.** Ask whether the cut point can tell a repeated score from a new one. Let them run `value-limits-top`.

## Prerequisites

- Sorted arrays, and what sorted order means for where values sit.
- Walking two lists in one pass.
