## Pattern

Count the ways to reach each cell from the cells before it. Each cell's answer is built from its neighbours, so the grid fills in one direction.

## Key insight

Every route reaches a cell from above or from the left. So a cell's count is the sum of those two, and a blocked cell's count is zero. Once the rule is clear, one row of counts is enough to hold everything you need.

## Questions that lead there

1. How many routes reach the cell right of the start in a single row? How many reach the cell below it?
2. Where can a route come from to reach any cell other than the top row or left column?
3. If you knew the counts for the two cells before a cell, could you find its count?
4. What should a blocked cell hold, and why?
5. What happens to every cell past a wall in the top row?
6. Which parts of the table do you still need once you have finished a row?

## Traps

- **Carrying counts past a wall in the top row.** Ask: "A wall in the top row blocks the way. Can the robot reach the cells past it from the left?" Let them run `first-row-wall`.
- **Skipping a blocked cell without zeroing it.** Ask: "After you pass a wall, what count does the blocked cell still hold?" Let them run `wall-across`.
- **Letting the start be free by default.** Ask: "What if the robot cannot stand on its first cell?" Let them run `blocked-start`.

## Prerequisites

- Nested loops over a grid.
- Adding counts and reasoning about what a count means.
- Recognising that a sum over the cells before a point can be stored and reused.
