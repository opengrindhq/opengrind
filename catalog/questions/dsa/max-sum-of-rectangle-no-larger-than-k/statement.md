You are given a grid of integers, `matrix`, and an integer `k`.

A rectangle is every cell where some neighbouring rows cross some neighbouring columns. It can be a single cell, part of a row, or the whole grid. Its total is the sum of its cells.

Return the largest total that is not above `k`. A total equal to `k` counts. The answer can be negative.

At least one rectangle always has a total of `k` or less.

<figure data-figure="question"></figure>

## Constraints

- `1 <= matrix.length <= 100`
- `1 <= matrix[0].length <= 100`, and every row has the same length
- `-100 <= matrix[i][j] <= 100`
- `-10^5 <= k <= 10^5`
