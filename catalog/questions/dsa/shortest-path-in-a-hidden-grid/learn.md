## Pattern

A grid you can only see one neighbour at a time. You must first explore enough of it to know the map, and then solve the ordinary shortest path problem on the map you have built.

## Key insight

The unknown grid is only hard to read, not hard to measure. Learn every reachable open cell once, then count steps on that known map. Counting steps is cheap once the map exists.

## Questions that lead there

- What can you learn about the grid from one cell, and how do you learn about the cells beyond it?
- How do you explore every reachable cell without asking about the same cell over and over?
- Once you know the map, which search finds the fewest steps from the start?
- Could you find the answer on the way, the first time you reach the target? What might be wrong with that?

## Traps

- `dfs-trap`: returning the moves of the first route that reaches the target can give a long detour instead of the shortest route.
- `maze-detour`: counting the straight-line steps to the target ignores the walls, which here force a route three times as long.
- `split-large`: a walk that does not report -1 when the target is cut off returns a distance that does not exist.

## Prerequisites

Depth-first and breadth-first search on grids, storing a map as a set of coordinates, and reading a graph through an interface.
