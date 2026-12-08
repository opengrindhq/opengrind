## Pattern

Search outward from every starting cell, extending a path one letter at a time and never reusing a cell.

## Key insight

Each path is built one letter at a time. A cell may appear only once on a path, so mark it while it is on the current path and unmark it when the path moves on. That way every path is counted once, and nothing leaks into the next walk.

## Questions that lead there

1. Which cells can hold the first letter of the word?
2. From a cell holding one letter, which cells can hold the next one?
3. What stops a path from using the same cell twice?
4. If you mark a cell while it is on the path, what must you do before you leave it?
5. When a path can't go any further, what should the search do?

## Traps

- **Stepping straight back.** Ask whether a path may return to the cell it just left. Let them run `revisit-trap`.
- **Only four directions.** Ask which neighbours the statement lists. Let them run `diagonal-trap`.
- **Counting starts.** Ask what happens when one start cell begins two paths. Let them run `many-paths-trap`.
- **Wrapping around the edge.** Ask whether a path can go from one side of the grid to the other. Let them run `wrap-row`.

## Prerequisites

- Grids as two-dimensional arrays, with bounds checks on every step.
- Recursion, and undoing a change when a recursive call returns.
