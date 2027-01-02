## Pattern

Dynamic programming on a grid: answer a yes-or-no question for each cell, in an order where the cells it depends on are already done.

## Key insight

The last move into a cell comes from above or from the left. So a flat cell is reachable exactly when one of those two is, and the start is reachable with no move.

## Questions that lead there

1. Show `question`. Which moves can the robot make, and what stops it?
2. How would you find a route with no cleverness at all? What do you do when a move leads to a dead end?
3. Show `every-route`, then step through it. Which flat cell is searched twice, and why does the second search tell us nothing new?
4. How fast can those repeats grow on a 100 by 100 grid?
5. Turn it around. Stand on any cell: which cells could the robot have been on just before?
6. So what do you need to know about those two cells to answer this one?
7. In what order can you visit the cells so that both answers are always ready?
8. Which cell needs no neighbour at all?
9. Show `reach`, then step through it. Why does cell 2, 0 say false when it is flat?

## Traps

- **Asking whether a neighbour is flat.** The neighbour must be reachable too. Ask: "Could the robot ever stand on that neighbour?" Let them run `wall-row`.
- **Forgetting the start.** With no cell marked first, nothing is ever reachable. Let them run `example-3`.
- **Calling an obstacle reachable.** A reachable cell beside it isn't enough. Let them run `obstacle-target`.
- **Treating the whole first column as reachable.** An obstacle cuts off every cell below it. Let them run `example-2`.
- **Always moving right when it can.** Ask what happens when that road ends. Let them run `example-1`.
- **Trying only the two routes that turn once.** Let them run `zigzag-trap`.
- **Swapping the row and the column.** The first number is the row. Let them run `down-only`.

## Prerequisites

- Reading a grid by row and column, with checks at the edges.
- Recursion, for the first approach.
