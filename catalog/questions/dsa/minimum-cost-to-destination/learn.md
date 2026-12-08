## Pattern

A shortest path where each step costs either 0 or 1.

## Key insight

Sideways steps are free, so only changes of row cost anything. Because every cost is 0 or 1, a double-ended queue can stay sorted by cost: free steps go to the front and paid steps go to the back. The first time a cell leaves the front, its cost cannot be improved.

## Questions that lead there

1. Which steps change the cost, and which leave it alone?
2. If every step cost 1, which search would you use? What breaks when some steps cost nothing?
3. Could a cell be reached more cheaply later, after you first recorded a higher cost?
4. If free steps go to the front of the queue and paid steps go to the back, what stays sorted?
5. When can you trust a cell's recorded cost?

## Traps

- **Counting every step.** Ask whether a sideways step adds to the cost. Let them run `straight-row`.
- **Swapping the costs.** Ask which direction the statement charges for. Let them run `column-run`.
- **Forgetting the start cell.** Ask what happens if the starting cell is blocked. Let them run `start-blocked`.

## Prerequisites

- Breadth-first search on a grid.
- Dijkstra's idea of settling cells in cost order.
- Double-ended queues.
