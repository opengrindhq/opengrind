You are given a grid of integers with `m` rows and `n` columns. Either can be 1, and values can repeat.

Walk the grid in a spiral. Start at the top-left cell and move right. Turn clockwise when the next cell would be off the grid or one you have already visited: right, then down, then left, then up, then right again. The walk ends when every cell has been visited once.

Return the values in the order the walk visits them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10`
- `-100 <= matrix[i][j] <= 100`
