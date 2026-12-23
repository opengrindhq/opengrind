## Pattern

Breadth-first search from many starts at once, one step further per layer.

## Key insight

Turn the search around: every zero starts in the same queue with 0 steps. Cells leave the queue in order of distance, so the first cell to reach a neighbour gives it its smallest number. Each cell joins once.

## Questions that lead there

1. Show `question`. Pick the cell in row 1, column 2. Why is its answer 2?
2. How would you find one cell's answer with no cleverness at all? Show `each-cell`, then step through it.
3. How many cells did those searches look at between them, in a grid of four? What would happen in a row of 10,000 cells?
4. Which cells have an answer before any search starts?
5. If you know a cell is d steps from a zero, what can you say about its neighbours?
6. Suppose the numbers spread from one zero only. Show `one-zero`, then step through it. Where do they go wrong, and why?
7. So which cells should be in the queue at the start? Show `spread`, then step through it.
8. Look at the colours in the queue. Why can no cell taken off later give a smaller number?
9. Some steps add nothing. Why is it safe to leave those neighbours alone?

## Traps

- **Starting from one zero.** Ask: "What if the cell you are measuring is closer to a different zero?" Let them run `two-zeros-trap`.
- **One pass over the grid.** Ask: "Which zeros can a single pass from the top left reach a cell through?" Let them run `corner-zero-trap`.
- **Giving the number when a cell leaves the queue.** Ask what happens when two neighbours both reach the same cell before it leaves.
- **A search for each cell.** It gives the right answers, but too slowly. Let them run `long-row-max`.

## Prerequisites

- A queue: cells join at the back and leave from the front.
- Reading a grid as cells with up to four neighbours.
