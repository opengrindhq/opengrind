## Pattern

Count the ways a process can be in each state after each step, and add up what leaves the system.

## Key insight

Paths that stand on the same cell after the same number of moves share their future. So instead of listing paths, keep one count per cell. Each move passes the counts along, and the paths that step off the grid are added to the answer and dropped.

## Questions that lead there

1. How many paths are there in all, and why is listing them one by one too slow?
2. If two paths stand on the same cell after the same number of moves, do they need to be told apart later?
3. After one move, which cells have paths on them, and how many on each?
4. When a path leaves the grid, what happens to it, and where should its count go?
5. How many moves does the ball get, and how do you make sure the last one is used?

## Traps

- **Stopping one move early.** The last allowed move is never made. Let them run `strip-last-move`.
- **Counting exits only on the final move.** A path can leave early, and it still counts. Let them run `one-cell-spare-moves`.
- **Listing every path on the biggest grid.** The number of paths can grow up to four times with every move. Let them run `random-max`.

## Prerequisites

- Two-dimensional arrays, and a loop over the four neighbours of a cell.
- Keeping a running total modulo a fixed number.
