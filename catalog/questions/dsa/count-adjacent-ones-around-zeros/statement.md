You are given a grid of 0s and 1s with `N` rows and `M` columns, as a list of rows.

For each 0, count the 1s right beside it: above, below, left or right. Diagonal cells don't count, and neither does anything outside the grid.

Return the sum of these counts over every 0. A 1 that sits beside several 0s is counted once for each of them. If the grid has no 0s, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N, M <= 1000`
- Each cell is 0 or 1
