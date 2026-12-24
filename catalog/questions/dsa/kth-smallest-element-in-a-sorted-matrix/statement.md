You get a grid of integers with `n` rows and `n` columns. No value is smaller than the one to its left or the one above it, so every row and every column is sorted from smallest to largest.

Return the k-th smallest value in the whole grid, counting from 1. Every cell counts, so a value that appears in two cells takes up two places in the order.

<figure data-figure="question"></figure>

Use less than O(n^2) extra memory. That rules out copying every cell into a new list.

## Constraints

- `1 <= n <= 300`
- `-10^9 <= matrix[i][j] <= 10^9`
- `1 <= k <= n^2`
