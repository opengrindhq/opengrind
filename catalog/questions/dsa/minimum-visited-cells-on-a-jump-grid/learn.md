## Pattern

Breadth-first search where one move can land on many cells, with union-find links that skip the cells already reached.

## Key insight

Every move adds one cell, so cells taken in order of their numbers give each new cell its smallest number at once. After that nobody needs to look at it again. Links in each row and column lead straight past it.

## Questions that lead there

1. Show `question`. The blue cell holds 2. Where can one move from it land?
2. Which cells could make the last move into a given cell? Show `look-back`, then step through it.
3. Each cell looks back over its whole row and column. How many looks is that for one row of 100,000 cells?
4. What if we always jump to the biggest number in range? Show `biggest-first`, then step through it.
5. What does the number in a cell tell you, and what does it not tell you?
6. Every move costs one cell. In what order should we take cells, so the first number a cell gets is the best one? Show `outward`, then step through it.
7. In that picture, row 1, column 1 covers a cell that already has a number. Why is it safe to skip it?
8. Suppose each jump covers thousands of cells, and most have numbers already. Where does the time go?
9. How could a reached cell tell you where to look instead? Show `leap`, then step through it.
10. A cell can be reached from the left or from above. Which lists must know about it?

## Traps

- **Always taking the biggest number.** Ask what a big number says about the distance to the finish. Let them run `big-number-trap`.
- **Returning moves, not cells.** Ask how many cells are on the path when the start is the finish. Let them run `single-cell`.
- **Stopping one short of the full jump.** Ask where a cell holding 1 can land. Let them run `two-cells-open`.
- **Marking a reached cell only in its row.** Ask who else could land on it, coming from above. The numbers stay right, but `square-small-steps` runs out of time.
- **Marking a cell when it leaves the queue.** Ask how many cells could add it before then. The answer stays right, but `tall-wide-values` queues the same cells many times and runs far too long.
- **Checking every cell in every range.** Ask what happens when long jumps overlap. No test here is built to catch it, so work out the looks for one long row together.

## Prerequisites

- Queues, and breadth-first search on a plain grid.
- Following links in a list until one points to itself.
