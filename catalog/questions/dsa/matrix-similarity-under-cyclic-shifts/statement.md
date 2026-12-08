You are given an `m` by `n` grid of integers `mat`, with rows numbered from 0, and an integer `k`. Every row has the same length.

Repeat the following `k` times. Each even-numbered row (0, 2, 4, ...) shifts one place to the left, and the value that falls off the front wraps around to the end. Each odd-numbered row shifts one place to the right, and the value that falls off the end wraps around to the front.

Return `true` if the grid after all `k` rounds is the same as the grid you started with, and `false` otherwise.

## Constraints

- `1 <= mat.length <= 25`
- `1 <= mat[i].length <= 25`
- `1 <= mat[i][j] <= 25`
- `1 <= k <= 50`
