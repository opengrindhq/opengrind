## Pattern

Explore connected regions of a grid with a search, and use the edge of the grid to tell which regions count.

## Key insight

A region of land is closed exactly when the search from it never reaches the edge. So you do not need to test each island one at a time: clear every island that reaches the edge first, and whatever is left is closed.

## Questions that lead there

1. Which land cells could ever be part of a closed island?
2. If an island touches the edge, can it be closed? Why not?
3. Once the edge-touching land is gone, what does each remaining patch look like?
4. How do you make sure one patch is counted once, however many cells it has?
5. Do steps that go diagonally join two patches of land?

## Traps

- **Judging an island by its first cell.** The first cell in scan order can be inside the grid while the island reaches the edge elsewhere. Let them run `border-hook`.
- **Checking only some of the edges.** An island can touch the bottom or the right side. Ask which sides the check covers. Let them run `bottom-touch`.
- **Joining islands that touch at a corner.** Ask whether two cells that only meet diagonally are one island. Let them run `diagonal-touch`.

## Prerequisites

- Grids as two-dimensional lists, and their rows and columns.
- Searching a region from one cell, with a stack or a queue, and marking the cells you have seen.
