## Pattern

Flood fill on a grid: walk each island once, and judge it on every cell the walk visits.

## Key insight

An island is a sub-island only if none of its cells is water in the first grid. The walk that marks an island visits every cell anyway, so check each one on the way. One bad cell fails the island, but the walk still goes to the end.

## Questions that lead there

1. Put up `question`. How many islands does the second grid have, and which are land in the first grid all the way?
2. The single cell in the bottom row touches another island at a corner. Is it part of that island?
3. You find a land cell in the second grid, and it is land in the first grid too. What do you know about its island so far?
4. Put up `first-cell`, then step through it. Before the last step, ask what this version returns, and what it should return.
5. So how many cells of an island must you check? How many bad ones does it take to fail it?
6. Put up `scan`. When the scan meets land not seen yet, why must it be a new island?
7. The scan reaches the second cell of an island. Why does it skip it?
8. How do you reach every cell of an island from one of them? Put up `walk`. Before each step, ask which cells are waiting.
9. Stop when `is_sub` turns false. Is there any reason to keep walking this island?
10. How many times can one cell go on the stack? What does that make the cost?

## Traps

- **Checking one cell.** Ask: "The first cell is land in the first grid. Is the island a sub-island?" Let them run `gap-in-middle`.
- **Stopping the walk early.** Ask: "The first cell is water in the first grid. Do you still walk the rest?" Let them run `bad-cell-first`. Stopping there returns 1, not 0.
- **Keeping only the last check.** Setting the verdict afresh at each cell lets a later good cell hide a bad one. Let them run `gap-in-middle`.
- **Starting again from seen land.** Without the seen check in the scan, `identical-grids` returns 4, one for each cell. The answer is 1.
- **Joining across corners.** Ask whether two cells that meet only at a corner share an island. Let them run `diagonal-touch`.
- **Deep recursion on a long island.** Ask how many calls are open at the far end of a long, winding island. Let them run `serpentine`.

## Prerequisites

- Grids as lists of rows, and checking that a cell is inside the grid.
- A stack: the last item put on is the first taken off.
