## Pattern

Flood a grid from its edge with one search that has many starts. Then count the land the flood never reached.

## Key insight

Every walk that leaves the grid passes through land on the edge. So one flood that starts from all the land on the edge reaches exactly the land that can walk off. Any land it misses is an enclave.

## Questions that lead there

1. Put up `question`. Which land cells can walk off in a single step?
2. The land at row 2, column 2 touches the land at row 1, column 3 at a corner. Does that let it out?
3. Can you tell whether a land cell is shut in by looking only at its four neighbours?
4. How would you check one land cell for certain? Put up `each-cell` and step through it.
5. Look at the three searches that ran out of land. What work do they repeat? What would a grid full of land with sea round the edge do to this?
6. Which land do you know can walk off before any search?
7. If a cell can walk off, what can you say about land beside it? Put up `flood`. Before each step, ask which cells will join the queue.
8. The queue is empty. What do you know about the land not reached?
9. Why does no cell join the queue twice?
10. What would change if the search also stepped across corners? Put up `corner-step` and step through it.

## Traps

- **Counting all the land away from the edge.** Ask: "Can that inner cell use the land next to it?" Let them run `trap-interior-linked`.
- **Stepping diagonally.** Ask whether a walk can cross a corner. Let them run `trap-diagonal`.
- **Marking a cell only when it is taken off.** Ask what happens when two waiting cells touch the same new land. It joins the queue twice. Without a second check as it comes off, the queue blows up on a large block of land.
- **Starting from one edge cell only.** Ask: "Could another group of land touch the edge somewhere else?" Let them run `example-1`.

## Prerequisites

- The four side neighbours of a grid cell, and checking that a cell is inside the grid.
- A search with a queue that never adds a cell twice.
