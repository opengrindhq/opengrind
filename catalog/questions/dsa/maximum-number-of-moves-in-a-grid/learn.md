## Pattern

A walk across a grid where each step moves one column right, and the best walk from a cell depends only on the column to its right.

## Key insight

Every cell's best count depends only on the next column. So compute the best count for each cell from right to left, one column at a time. The answer is the largest count in the first column. A cell's count is reused by every walk that passes through it.

## Questions that lead there

1. From a cell, what does the rest of the walk depend on?
2. Which cells can a step from row r reach in the next column?
3. If you knew the best count for every cell in the next column, how would you get the count for one cell here?
4. Why is it safe to work from the last column back to the first?
5. How many walks pass through each cell, and what does that say about recomputing its count?

## Traps

- **Taking the biggest step each time.** Ask: "What does the largest step cost you one column later?" Let them run `greedy-trap`.
- **Forgetting the cell above.** Ask: "Which three cells can you step to from one cell?" Let them run `upward-trap`.
- **Accepting a step to an equal value.** Ask: "The statement says strictly bigger. Does 7 count as bigger than 7?" Let them run `equal-tiles`.

## Prerequisites

- Dynamic programming over a grid.
- Filling a table in a set order.
