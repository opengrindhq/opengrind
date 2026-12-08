## Pattern

Breadth-first search on an unweighted grid between fixed sequence waypoints.

## Key insight

Because the problem requires cutting trees from shortest to tallest, the sequence of destinations is completely determined. You do not need to search for an optimal ordering across all trees; you only need to find the shortest path between consecutive trees in the sorted list. Breadth-first search finds each shortest path independently in unweighted grid steps.

## Questions that lead there

1. Can you cut the trees in any order you like, or is the order already decided?
2. Once the order of trees is fixed, how do you find the minimum steps to reach the next tree from your current cell?
3. Can you walk through a cell that contains a tree taller than the one you are currently targeting?
4. What happens if the start cell `(0, 0)` is an obstacle?
5. What should you return if a breadth-first search exhausts all reachable cells without reaching the target?

## Traps

- **Using Manhattan distance.** Direct distance formulas ignore obstacles that force detours. Run `detour-trap`.
- **Treating uncut trees as obstacles.** Taller trees can be walked through freely before they are cut down. Run `walk-through-tree-trap`.
- **Blocked starting cell.** If the starting cell has value 0, no movement is possible. Run `start-blocked`.

## Prerequisites

- Sorting elements by a custom key or tuple.
- Standard breadth-first search on a 2D matrix.
