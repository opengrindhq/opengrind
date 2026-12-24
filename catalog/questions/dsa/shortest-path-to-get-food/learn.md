## Pattern

Breadth-first search on a grid: visit cells in order of distance from the start, and stop at the first food.

## Key insight

Every move costs the same, so a queue hands out cells in order of their distance. The first food that comes off is the nearest, and no cell needs a second visit.

## Questions that lead there

1. Show `question`. How many moves away is each food cell, and which one decides the answer?
2. How would you find the fewest moves with no cleverness at all? Show `every-route`, then step through it.
3. Look at the tree. Which cells did it enter more than once?
4. What if we enter each cell only once, and stop at the first food? Show `first-found`, then step through it.
5. The walk returned 6 and the answer is 4. What was wrong with the order it visited cells in?
6. Which cells are one move from the start? Which are two moves away? In what order should we visit them?
7. What could hold the waiting cells, so the nearest always comes out first? Show `layers`, then step through it.
8. When the food with number 2 comes off, the other food is waiting with 3. Could anything not yet visited be nearer?
9. How do you know when no food can be reached? What happens to the queue on the second example?

## Traps

- **Walking straight at the food.** Ask what happens when an obstacle is in the way. Let them run `detour-around-wall`.
- **Stopping at the first food a deep walk finds.** Ask whether the first food found must be the nearest. Let them run `long-way-first`.
- **Moving diagonally.** Ask which four moves the statement allows. Let them run `diagonal-only`.
- **Numbering a cell when it leaves the queue.** Ask how many neighbours could add it before then. The answer stays right, but `large-open-field` queues the same cells many times.
- **No food at all.** Ask what ends the loop when nothing is found. Let them run `start-alone`.

## Prerequisites

- Queues: adding at the back and removing from the front.
- Grids as a list of rows, and checking that a neighbour is inside the grid.
