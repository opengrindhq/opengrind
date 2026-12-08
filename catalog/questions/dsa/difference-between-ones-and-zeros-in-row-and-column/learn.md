## Pattern

A grid problem where every cell's answer is built from its row and its column. Compute the line parts once, then combine.

## Key insight

Cells in the same row share everything that comes from the row. So the row's part, and the column's part, are each worth computing once, not once per cell.

## Questions that lead there

1. For one cell, which of its four numbers come from its row, and which from its column?
2. How many cells share a row with this one? Do they need the row's count again?
3. Can the zeros be found without counting them, given the line's length?
4. Once you have a count per row and per column, how many steps does each cell need?
5. What does a row's zero count depend on: the number of rows, or the number of columns?

## Traps

- **Counting zeros against the wrong length.** Ask: "How many cells are in one row, and how many in one column?" Let them run `wide-grid-trap`.
- **Recounting for every cell.** Ask: "How often do you count the same row?" Let them run `max-wide-row` and watch it run out of time.
- **Forgetting that a cell counts itself.** Let them run `one-cell-zero`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Summing a row or a column.
- Reusing a computed value across many cells.
