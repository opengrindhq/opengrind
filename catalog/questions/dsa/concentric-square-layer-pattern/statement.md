Given a whole number `n`, build a square grid with `2n-1` rows and `2n-1` columns. Number the rows and the columns from 0. The middle row and the middle column are both at position `n-1`.

The value of a cell is one more than the smaller of two distances: how many rows it is from the middle row, and how many columns it is from the middle column.

Return the grid as a list of rows, where each row is a list of numbers.

## Constraints

- `1 <= n <= 100`
