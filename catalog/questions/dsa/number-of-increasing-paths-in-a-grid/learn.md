## Pattern

Counting paths on a grid where each step must go to a bigger number. The steps form no loops, so the counts can be built from the bigger cells down to the smaller ones.

## Key insight

A path only climbs. So the paths starting at a cell are the cell alone, plus the paths starting at each strictly bigger neighbour. If you handle the biggest cells first, every count you need is ready when a smaller cell comes up.

## Questions that lead there

1. Can a path ever come back to a cell it has already left? Why not?
2. If you knew how many paths start at each bigger neighbour, how would you count the paths from one cell?
3. Which cells can you finish first?
4. What order makes sure every bigger neighbour is done before its smaller neighbour?
5. What does the answer look like once every cell has its count?

## Traps

- **Flat steps.** Ask whether a path can go from a cell to an equal cell. Let them run `equal-pair`.
- **Only down and right.** Ask which way a path can go when the next cell is above. Let them run `upward-climb`.
- **Walking every path.** Ask how many paths the largest grid can have. Let them run `rising-grid` and see the time.

## Prerequisites

- Graphs as grids, with four neighbours per cell.
- Sorting, and memoised counts that are reused.
- Taking a result modulo a number.
