## Pattern

Search from the edge inward instead of from each cell outward, so one search answers the question for every cell.

## Key insight

A land cell is safe from enclosure exactly when a walk of land reaches the border. So the cells that can escape are the ones reachable from the border, and one search that starts from every border cell at once finds all of them together.

## Questions that lead there

1. If each land cell runs its own search, how many cells can one search revisit?
2. Which land cells can walk off the grid in a single step?
3. If a cell can reach a border land cell, can it walk off? What about a cell that can't?
4. Can one search start from all the border land cells at once?
5. Which moves does a walk allow, and does a corner touch count?
6. After the search, which land cells are left, and what are they?

## Traps

- **Counting the inside.** Ask whether an inner land cell can connect to the edge through the land next to it. Let them run `trap-interior-linked`.
- **Stepping diagonally.** Ask whether a corner touch lets a walk leave the grid. Let them run `trap-diagonal`.
- **Forgetting the edge itself.** A land cell on the border can walk off directly. Let them run `single-cell`.

## Prerequisites

- Breadth-first search with a queue.
- Grids as graphs, where each cell has up to four neighbours.
- Counting the cells a search did not visit.
