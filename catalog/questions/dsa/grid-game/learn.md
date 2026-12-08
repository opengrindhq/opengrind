## Pattern

One player's choice changes what is left for the other. Find the choices that matter, and compare the leftovers at each one, rather than trying every pair of routes.

## Key insight

If the first robot turns down at column `j`, the second robot gets the bigger of two leftovers: the top row right of `j`, or the bottom row left of `j`. Moving `j` one column changes only those two totals, so the best turn is found in one pass.

## Questions that lead there

1. If the first robot turns at column `j`, which cells does it empty?
2. Which cells can the second robot still use? Can it use both leftover parts in one route?
3. How does each leftover total change when `j` moves one column right?
4. Why is the first robot's own score not the right thing to maximise?
5. What is the smallest amount of work that lets you compare every turn?

## Traps

- **Taking the most points for the first robot.** Ask whether that route leaves the second robot a poor path. Let them run `greedy-trap`.
- **Counting the cell under the turn.** Ask whether the first robot has already taken that bottom cell. Let them run `middle-best`.

## Prerequisites

- Running totals over a row.
- Comparing two options that depend on one changing position.
