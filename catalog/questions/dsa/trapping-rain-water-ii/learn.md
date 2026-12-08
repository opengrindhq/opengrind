## Pattern

Work inward from the outside of a grid, always taking the lowest cell on the edge of what is explored, so that water is measured from the lowest way out.

## Key insight

Water in any cell can only leave by the lowest path to the border. If you explore cells in order of their level, starting from the border, the first time a cell is reached gives its true water level. Each cell's level is the higher of its own height and the level of the cell you came from.

## Questions that lead there

1. Which cells can water leave through? What does that say about the lowest of them?
2. If a cell is lower than the level of the cell next to it, what happens to the water there?
3. Is one pass over the grid enough, or can a cell's level depend on a cell far away?
4. In what order should you visit cells so that each one is final when you reach it?
5. Which structure hands you the lowest unvisited cell quickly?

## Traps

- **Rows on their own.** Ask whether water in a row can drain up or down. Let them run `row-drain-trap`.
- **Straight lines only.** Ask whether a path to the border has to be straight. Let them run `rays-trap`.

## Prerequisites

- Grids as graphs, with four neighbours per cell.
- Heaps for "the smallest item first".
- Shortest-path thinking, where the cost of a route is its highest point, not a sum.
