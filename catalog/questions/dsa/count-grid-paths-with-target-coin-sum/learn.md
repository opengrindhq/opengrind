## Pattern

Dynamic programming over a grid cell and a running total. Each cell keeps a count of paths for every total from 0 to `k`.

## Key insight

Two paths that reach the same cell with the same total have the same futures. So one count can stand for both, and nothing else about them needs remembering.

## Questions that lead there

1. Show `question`. Which cells can a path reach the last cell from?
2. How would you find the answer with no cleverness at all? Show `walks`, then step through it.
3. Why was it safe to stop the crossed-out path before the last cell?
4. At the end, two boxes are tinted alike. What do they have in common, and what was done twice?
5. If a cell only remembered how many paths reach it, could you still answer the question? What else does it need to remember?
6. Show `boxes` at its start. What should the first cell's strip hold?
7. This cell holds 1 coin. Where does a count from the cell to its left land? Step to the second cell.
8. What happens when two counts land in the same box? And when they land in different boxes? Step to the second row.
9. Which single box holds the answer? Step to the end.
10. Which cells does one cell read? So how many rows must the code keep?

## Traps

- **Adding up the whole last strip.** Ask: "Does a path that collects 7 count when the target is 8?" Let them run `trap-exact`.
- **Leaving out the first cell's coins.** Starting the first cell at total 0 makes every total too small. Let them run `one-cell-hit`.
- **Keeping only which totals are possible, not how many paths reach each.** Ask what happens when two paths meet with the same total. Let them run `example-2`.
- **Putting totals above the target in the last box.** A path past the target would count as a hit. Let them run `one-cell-miss`.
- **Treating a path as finished when it reaches the target.** Cells with no coins may still lie ahead, with choices between them. Let them run `zero-grid`.

## Prerequisites

- Walking a grid row by row.
- Counting the right-and-down paths of a grid without coins.
- Why a count is kept modulo a large number.
