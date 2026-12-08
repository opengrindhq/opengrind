## Pattern

Count connected groups of land, and keep only the groups that pass a test on every cell.

## Key insight

An island in the second grid is a sub-island only if all its cells are land in the first grid. Checking one cell is not enough. Walk the whole island once, and decide during that walk.

## Questions that lead there

1. What makes two land cells part of the same island?
2. If you find an island in the second grid, how do you make sure you never walk it again?
3. For one island, what would make it fail? Does it take one bad cell or all of them?
4. Where do you check a cell against the first grid, before or during the walk?
5. What goes wrong if the island is long and you walk it by recursion?
6. Once an island has been walked, what do you do with the answer for it?

## Traps

- **Checking one cell.** Ask: "The first cell is land in the first grid. Is the island a sub-island?" Let them run `gap-in-middle`.
- **Counting the same island twice.** Ask what happens if a cell is not marked before its neighbours are checked. Run `identical-grids` and watch the count.
- **Diagonal neighbours.** Ask whether cells touching at a corner share an island. Let them run `diagonal-touch`.
- **Stopping the walk early.** Ask: "If the first cell is water in the first grid, do you still walk the rest of the island?" Let them run `bad-cell-first`.
- **Deep recursion on a long island.** Ask how many calls a walk makes before it returns. Let them run `serpentine`.

## Prerequisites

- Walking a grid with depth-first or breadth-first search.
- Marking visited cells so a search does not repeat work.
