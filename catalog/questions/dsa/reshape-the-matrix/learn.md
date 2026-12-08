## Pattern

Read a grid in a fixed order, then write the same values into a grid of another shape.

## Key insight

Give every cell one number, its place in reading order. That number alone tells you where the cell goes in a grid of any shape. Division and remainder by the new column count do the rest.

## Questions that lead there

1. How many cells does each grid hold? When can one be refilled from the other?
2. If you number the cells from the top-left, what number does the first cell of the second row have?
3. For a grid with 3 columns, which row and column does number 5 go to?
4. Does the order in which you read the cells change the answer? Try reading down the columns.
5. What should you return when the counts do not match?

## Traps

- **Reading down the columns.** Ask which cell comes right after the 2 in the new grid. Let them run `column-major-trap`.
- **Dropping cells.** Ask what becomes of the extra cells when the counts differ. Let them run `short-count-trap`.
- **One cell.** Ask whether a single cell can be reshaped into a different size at all. Let them run `one-cell-too-big`.

## Prerequisites

- Two-dimensional arrays, and reading them row by row.
- Integer division and remainder.
