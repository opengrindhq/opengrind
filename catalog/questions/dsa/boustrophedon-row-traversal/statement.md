You are given a grid of integers with `N` rows and `M` columns. Read it in wave order:

- Read the first row from left to right.
- Read the second row from right to left.
- Keep switching direction with each new row.

Return all the values as one list, in the order you read them. Either side of the grid can be 1, and values can repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N, M <= 1000`
- `1 <= grid[i][j] <= 10^5`
