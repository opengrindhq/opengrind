## Pattern

Rows and columns that are both sorted let you skip a whole band of cells at once.

## Key insight

Going down a column only makes values smaller, so a negative cell has negative cells under it. The boundary between the two kinds moves left as you go down, so one pointer can follow it.

## Questions that lead there

1. How many cells would you check in a 100 by 100 grid? Is there a way to check fewer?
2. Look at one row. Where do its negatives start?
3. Look at one column. What happens to its values as you go down?
4. If a cell is negative, what can you say about the cell below it?
5. So where does the boundary go as you move down the rows?
6. Where could you start so that the pointer only ever moves one way?

## Traps

- **Counting rows.** Ask: "How many negatives are in a row with three of them?" Let them run `one-row-several-negatives`.
- **Skipping the last row.** Ask whether the loop ever reaches the bottom row. Let them run `last-row-negative`.
- **Counting zero.** Ask what the statement says about zero. Let them run `zero-cells`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Binary search on a sorted array, for the row-by-row approach.
