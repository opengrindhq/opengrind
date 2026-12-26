Build a class that holds a grid of whole numbers and lets you set a whole block of cells to one value.

The constructor receives a grid with `rows` rows and `cols` columns. Those starting values are what each cell holds until something changes it.

`update_subrectangle(row1, col1, row2, col2, new_value)` sets every cell in the block whose top-left corner is `(row1, col1)` and whose bottom-right corner is `(row2, col2)` to `new_value`. Both corners belong to the block.

`get_value(row, col)` returns the value that cell holds at that moment.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols <= 100`
- `1 <= rectangle[i][j] <= 10^9`
- `1 <= new_value <= 10^9`
- `0 <= row1 <= row2 < rows` and `0 <= col1 <= col2 < cols` for every update
- `0 <= row < rows` and `0 <= col < cols` for every read
- At most 500 calls in total to `update_subrectangle` and `get_value`
