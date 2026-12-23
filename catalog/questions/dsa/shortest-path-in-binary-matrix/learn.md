## Pattern

Breadth-first search on a grid: visit squares in order of distance, so the first visit to a square comes by a shortest route.

## Key insight

A queue hands out squares in order of how many squares their route has. So the first square to reach a neighbour gives it the smallest number it can have, and no square needs a second visit.

## Questions that lead there

1. Show `question`. Which moves does the route make, and why is the answer 3 and not 2?
2. How would you find the shortest route with no cleverness at all? Show `every-route`, then step through it.
3. Look at the tree. How often does it enter the same square?
4. What if we enter each square only once, and stop at the first route? Show `first-route`, then step through it.
5. Which square got a number that was too big, and which square could have reached it sooner?
6. In what order should we visit squares, so that the first visit is always the best one?
7. What could hold the squares that are waiting, so the nearest always comes out first? Show `layers`, then step through it.
8. A square already has a number. Can a later neighbour ever give it a smaller one?
9. How do you know there is no route at all?

## Traps

- **Only the four straight moves.** Ask which moves the statement allows. Let them run `diagonal-step`.
- **Returning the first route a deep walk finds.** Ask whether the first route to the corner must be the shortest. Let them run `two-routes`.
- **Counting moves, not squares.** Ask how many squares the route has when the grid is one open square. Let them run `single-open`.
- **Forgetting a blocked start.** Ask what happens when the first square is a 1. Let them run `blocked-start`.
- **Marking a square when it leaves the queue.** Ask how many neighbours could add it before then. The answer stays right, but `open-field` queues the same squares many times.

## Prerequisites

- Queues: adding at one end and removing from the other.
- Grids as a list of rows, and checking that a neighbour is inside the grid.
