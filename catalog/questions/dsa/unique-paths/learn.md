## Pattern

Count the ways to reach each cell from the cells before it, or find a shortcut that counts all the routes at once.

## Key insight

Every route makes the same number of down moves and right moves. So the question is only how to order those moves, and that count does not depend on the route's shape.

## Questions that lead there

1. In a 2 by 2 grid, how many moves does every route make, and how many are downs?
2. How many routes reach a cell in the first row? In the first column?
3. How many routes reach a cell from the cell above and the cell to its left, if those counts are known?
4. What is the number of ways to put two downs among four moves?
5. Can that count be built up one step at a time without a table?

## Traps

- **Starting the first column at zero.** Ask: "How many routes reach the cell one step down from the start?" Let them run `forgotten-column`.
- **Counting the routes by trying each one.** Ask how many routes a 100 by 7 grid has. Let them run `large-wide`.
- **Overflow in the middle of the count.** Ask what the largest product in the formula can be. Let them run `large-balanced`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Simple counting: orders of moves, and why the same moves in a different order give a new route.
- Integer division that stays exact.
