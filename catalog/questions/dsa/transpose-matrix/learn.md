## Pattern

Build a new grid by working out where each cell goes, with its row and column numbers traded.

## Key insight

The value at row `i`, column `j` goes to row `j`, column `i`. The same trade gives the size: the answer has one row for each column of the original, and one column for each row.

## Questions that lead there

1. Show `question`. The top row is tinted in the original. Where are those values in the grid to return?
2. The 5 is at row 0, column 2. What are its row and column numbers in the answer?
3. So what happens to the two numbers of any cell?
4. Before writing any value, you need a grid to write into. How many rows and how many columns must it have, and why?
5. Show `copy`, then step through it. When the code finishes a row of the original, what has it filled in the answer?
6. What happens to a cell whose row and column numbers are equal? Does the code need a special case?
7. Can two cells of the original land in the same place? Why not?
8. What goes wrong if the answer gets only as many rows as the smaller side? Show `too-few-rows`, then step through it.
9. How much work is this for `m` rows and `n` columns, and how much memory?

## Traps

- **Too few rows.** Making only as many rows as the smaller side loses columns of a wide grid. Ask how many rows four columns need. Let them run `wide-trap`.
- **Assuming a square grid.** Using the row count for both sides reads past the end of a row when the grid is tall. Let them run `tall-trap`.
- **Giving the answer the original's shape.** Ask what size a single row of five values becomes. Let them run `one-row-wide`.
- **Writing into the original grid.** Copying a cell over its partner loses the partner's value before it is read. Ask what is left of the 7, then let them run `square-two`.

## Prerequisites

- Grids as lists of rows, read and written by row and column.
- Nested loops over rows and columns.
