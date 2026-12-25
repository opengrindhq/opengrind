## Pattern

Walking connected components on a grid: scan for water not visited yet, walk everything joined to it, and add up the fish on the way.

## Key insight

Going back over a cell is free, so one start catches its whole pool and every start in a pool catches the same. Add up each pool once and keep the largest total.

## Questions that lead there

1. Show `question`. If the fisher starts on the 2, which fish can they catch? What if they start on the 4?
2. In a plus-shaped pool, can the fisher take all four arms? Show `turn-back`, then step through it.
3. So does the order of the moves matter? What do two starts in the same pool catch?
4. What would it cost to walk the pool again from every water cell?
5. What could you write down so each pool is added up only once? Show `scan`, then step through it. At each water cell, ask whether a walk starts there.
6. Which pool has the most cells, and which has the most fish?
7. During a walk, how do you remember the cells still to add? Show `walk`, then step through it. Before each step, ask which cells will join the queue.
8. In the pool of four, two cells touch the 4. When should it be marked: as it joins the queue, or as it leaves?
9. Could a function add up a pool by calling itself? Show `calls`, then step through it. Ask what each call returns before it does.
10. How much work does each cell cause, and how much can `visited` and the queue hold?

## Traps

- **Looking for one best route.** Clearing a cell's mark on the way out finds a route that uses each cell once. Ask: "Can the fisher step back to the middle?" Let them run `branching-water-trap`.
- **Taking the richest single cell.** Ask: "Does the fisher have to stop after one cell?" Let them run `pair-above-land`.
- **Moving across a corner.** Ask: "Can the fisher move from one 5 to the next?" Let them run `four-by-four-checkerboard`.
- **Marking a cell too late.** Ask: "Can two cells put the same neighbour in the queue before it leaves?" Let them run `two-by-two-all-water`.

## Prerequisites

- Walking a grid with two nested loops, and checking that a cell is inside it.
- Adding to the back of a queue and taking from its front.
- A function that calls itself and returns a value.
