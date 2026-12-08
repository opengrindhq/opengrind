## Pattern

Map every cell of a grid to a new position by swapping its row number and its column number.

## Key insight

A cell at row i and column j moves to row j and column i. The new grid has as many rows as the old one had columns. Once you see that the two numbers simply trade places, every cell is handled the same way.

## Questions that lead there

1. Pick one cell in a 2 by 3 grid. What are its row and column numbers in the flipped grid?
2. How many rows does the flipped grid have, compared with the original's columns?
3. Does the rule change when the grid is not square? Try a 3 by 2 grid.
4. Could you build the answer one row at a time, and what would each row be?
5. What happens to a cell whose row and column numbers are equal?

## Traps

- **Assuming a square grid.** Ask what the code reads when there are more rows than columns. Let them run `tall-trap`.
- **Stopping early.** Ask how many rows the answer needs when the grid is wide. Let them run `wide-trap`.
- **Forgetting the shape.** Ask what shape the answer should be before filling any cell. Let them run `one-row-wide`.

## Prerequisites

- Two-dimensional arrays, and reading and writing cells by row and column.
- Nested loops over rows and columns.
