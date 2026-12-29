## Pattern

Work out the best total for each cell from the cells one move before it, with one total for each grid you could be standing in. This is dynamic programming over a cell and a state.

## Key insight

A cell alone does not say enough: the grid you stand in decides what comes next. So each cell keeps two totals, one for each grid. Each comes from above or from the left in the same grid, or from a switch on that very cell.

## Questions that lead there

1. Show `question`. What does the tinted path pay in all? Can you find a cheaper one?
2. Suppose you make no guesses. What are all the ways on from one cell?
3. Show `every-path`, then step through it. How does a box get its answer from the boxes joined to it?
4. How many different answers are there in the last column of boxes? What is being wasted?
5. Turn it round, and ask for the least cost from the start to each cell. Would one total for each cell be enough?
6. Show `one-total`, then step through it. Which crossed-out total did the green path need, and why was it worth more than it looked?
7. So what must be kept for each cell?
8. In how many ways can you come to be in grid 2 on a cell? Which of them pays for the cell, and which pays the switch cost?
9. Show `two-totals`, then step through it. Why is a total sometimes orange? Which total gives the answer?
10. Which totals does a new row still read? How much memory does that leave?

## Traps

- **Keeping only the cheaper total.** Ask which total they would rather have before the last step. Let them run `example-4`.
- **Never switching.** Ask what grid 2 is for. Let them run `switch-at-start-trap`.
- **Allowing one switch only.** Ask whether you can come back to grid 1. Let them run `two-switches-needed`.
- **Paying for the switch cell twice.** Ask what was already paid before the switch. Let them run `example-1`.
- **Starting in grid 2 for free.** Ask what it costs to stand in grid 2 on the first cell. Let them run `example-3`.
- **Treating a missing neighbour as 0.** Ask what is to the left of the first column, and whether 0 would win the comparison. Let them run `single-column`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- The least path cost in one grid, moving right or down.
- A function that calls itself, and where it stops.
