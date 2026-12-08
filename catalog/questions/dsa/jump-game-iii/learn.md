## Pattern

Explore a graph whose nodes are cells and whose edges are jumps. Stop when a target cell turns up.

## Key insight

Each cell has at most two jumps out, and a cell can be reached by many routes. Mark each cell the first time you reach it. Then the walk looks at every cell at most once, whatever the route.

## Questions that lead there

1. If you stand on one cell, which cells can you reach in one jump? Which in two?
2. Can the same cell be reached by two different routes?
3. What happens to your walk if you go back to a cell you already left?
4. How many cells are there, and how many jumps does each one allow?
5. So how many times at most should each cell be explored?

## Traps

- **Only jumping right.** Ask: "Is there a route that moves left first?" Let them run `back-jump-needed`.
- **Left jumps below zero.** Ask what the row's first cell is, and what your code reads for a negative position. Let them run `wrap-around-trap`.
- **Looping forever.** Ask what happens if two cells jump to each other. Let them run `cycle-of-twos`.
- **Stopping on the first zero you see in the row.** Ask whether every zero in the row is reachable. Let them run `island-without-zero`.

## Prerequisites

- Lists and indexing.
- Breadth-first or depth-first search on a graph.
