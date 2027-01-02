You are given a grid of integers `mat` with `m` rows and `n` columns, and an integer `k`. Rows are numbered from 0.

One round shifts every row by one place:

- Each even-numbered row (0, 2, 4, ...) shifts left. Its first value wraps around to the end.
- Each odd-numbered row (1, 3, 5, ...) shifts right. Its last value wraps around to the front.

<figure data-figure="question"></figure>

Return `true` if the grid after `k` rounds is the same as the grid you started with, and `false` otherwise.

## Constraints

- `1 <= mat.length <= 25`
- `1 <= mat[i].length <= 25`
- Every row has the same length.
- `1 <= mat[i][j] <= 25`
- `1 <= k <= 50`
