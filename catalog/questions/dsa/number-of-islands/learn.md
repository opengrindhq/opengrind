## Pattern

Walk the grid once. Each time you meet land nobody has marked, explore everything connected to it, so every island is found exactly once.

## Key insight

Each island has one first cell in scan order. Finding that cell is the moment to count the island. Exploring the island marks its other cells, so the scan never counts them again.

## Questions that lead there

1. Which neighbours of a cell belong to the same island?
2. When you find land, what do you need to know before you can say it is a new island?
3. How can you make sure the same island is never counted twice?
4. From the cell you found, how do you reach the rest of its island? Which moves are allowed?
5. In what order would you explore the island, and how much memory does that order need?

Show `scan`, then step through it. Ask what the count did on each step, and why it stayed the same on the rest. Then show `flood`, and ask what happens to the stack when a cell is pushed.

## Traps

- **Counting corner touches.** Ask: "Does touching at a corner join two cells?" Let them run `diagonal-trap`.
- **Counting by top-left corners.** Ask whether a U-shaped island has only one top-left cell. Let them run `u-shape`.
- **Forgetting to mark cells.** Ask what the scan does when it reaches a cell of an island it has already explored. Let them run `all-land-small`.

## Prerequisites

- Walking a grid with two nested loops, and checking that a cell is inside the grid.
- Exploring connected cells with a stack or a queue.
