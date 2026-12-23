You are given a grid of integers, `matrix`, with `N` rows and `M` columns. Each row is sorted from smallest to largest. The columns can be in any order, and values can repeat.

<figure data-figure="question"></figure>

Return the median of all the cells: the value in the middle when every cell is put into one sorted list. A value that repeats is listed once for each cell that holds it.

The number of cells is always odd, so there is exactly one middle value.

## Constraints

- `1 <= N, M <= 10^5`
- `1 <= N * M <= 10^6`
- `N * M` is odd
- `1 <= matrix[i][j] <= 10^9`
- Each row is sorted from smallest to largest, and equal values can sit side by side
