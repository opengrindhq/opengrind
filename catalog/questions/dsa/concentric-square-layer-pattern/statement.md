Given an integer `n`, build a square grid with `2n - 1` rows and `2n - 1` columns. Number the rows and the columns from 0. The middle row and the middle column are both at position `n - 1`.

Each cell has two distances: how many rows it is from the middle row, and how many columns it is from the middle column. The value of the cell is the smaller of the two, plus 1.

<figure data-figure="question"></figure>

Return the grid as a list of rows, where each row is a list of integers.

## Constraints

- `1 <= n <= 100`
