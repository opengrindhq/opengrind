## Pattern

Work out the best total into each cell from the cells one move before it, row by row. This is dynamic programming on a grid.

## Key insight

The last move into a cell comes from above or from the left. So its smallest total is its own value plus the smaller of those two totals. Each cell is worked out once, and one row of totals is enough.

## Questions that lead there

1. Show `question`. What does the tinted route cost? Can you find a cheaper one?
2. What if you always step to the smaller value you can reach? Show `cheaper-step`, then step through it. What did the rule not see?
3. If no single move is safe, how can you be sure to find the smallest total? What are the choices at each cell, and at the edges?
4. Show `every-route`, then step through it. How does a box get its total from the boxes under it? Which cell is worked out twice?
5. How would the calls grow on a 200 by 200 grid? What would save the work?
6. Turn it round: take totals from the start into a cell. Where can the last move into it have come from? What about the top row and the left column?
7. Show `totals`, then step through it. Why are both totals always ready? How do the arrows give the route?
8. Which totals will never be read again once a row is done? Show `one-row`, then step through it. What does `best[c]` hold just before it is written?
9. Why must each row go left to right?

## Traps

- **Always taking the cheaper next step.** Ask what a cheap cell can lead to. Let them run `greedy-trap`.
- **Following a fixed route.** Ask whether the best route must go along the top row. Let them run `fixed-route-trap`.
- **Treating a missing neighbour as 0.** Ask what is to the left of the left column, and whether 0 would win the comparison. Let them run `one-column`.
- **Trying every route.** Ask how many times the finish would be asked in a large grid. Let them run `large-random`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- A function that calls itself, and where it stops.
