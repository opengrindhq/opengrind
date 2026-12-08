## Pattern

A grid count built from answers for smaller pieces. Each cell reuses the work done for its neighbours above and to the left.

## Key insight

A square block with a given bottom-right corner is only as big as the smallest of the three neighbours that lead into it. So one value per cell says how many squares end there, and the total is the sum of those values.

## Questions that lead there

1. Pick a 2 by 2 block of 1s. How many squares are inside it, and which of those did you already count when you counted the big one?
2. For one cell, which cells must be 1 for a square of side 3 to end there?
3. If a square of side 2 ends at a cell, what does that say about the three cells that lead into it?
4. Once you have one value per cell, what do you add up?

## Traps

- **Counting runs in each row.** Ask: "Is a row of five 1s five squares, or more?" Let them run `row-of-ones`.
- **Ignoring the diagonal.** Ask: "Can a square end here if the cell diagonally above-left is 0?" Let them run `hole-in-middle`.
- **Trying every square.** Ask: "How many times is the same cell checked for a big square?" Let them run `big-all-ones`.

## Prerequisites

- Two dimensional arrays and nested loops.
- Taking a minimum of several values.
