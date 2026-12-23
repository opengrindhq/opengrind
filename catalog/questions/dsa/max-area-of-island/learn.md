## Pattern

Flood fill on a grid: scan for land not seen yet, walk everything joined to it, and count what the walk visits.

## Key insight

One walk from any cell of an island finds its whole area. Mark every cell the walk reaches, and the scan never measures that island again.

## Questions that lead there

1. Show `question`. How many islands are there, and which is the largest? Ask about the single cell at the bottom.
2. Standing on one land cell, how would you find the rest of its island?
3. What if you did that from every land cell? How often would an island of 2,500 cells be walked?
4. What could you write down so each island is walked only once? Show `scan`, then step through it. At each land cell, ask whether a walk starts there.
5. Why must unseen land belong to a new island?
6. During a walk, how do you remember the cells still to visit? Show `walk`, then step through it. Before each step, ask which cells will go on the stack.
7. In the block of four, two cells have the same neighbour. When should that neighbour be marked: as it goes on the stack, or as it comes off?
8. What would a walk count if it also stepped across corners? Show `corner-steps`, then step through it.
9. How much work does each cell cause, and how much can `seen` and the stack hold?

## Traps

- **Joining cells across a corner.** Ask: "Do two land cells that touch only at a corner share an island?" Let them run `diagonal-touch`.
- **Keeping the first island.** Ask: "Is the first island the scan meets always the largest?" Let them run `first-found-trap`.
- **Marking a cell too late.** Ask: "Can two cells add the same neighbour before it comes off?" Let them run `full-land-small`.

## Prerequisites

- Walking a grid with two nested loops, and checking that a cell is inside it.
- Adding to a stack and taking from it.
