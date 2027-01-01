You are given two integers, `n` and `k`.

There are `n` cells in a row, numbered `0` to `n - 1`. At the start, every cell holds `1`.

Each second, all cells are replaced at the same time. A cell's new value is the sum of its own value and the values of all cells to its left, as they were before that second.

<figure data-figure="question"></figure>

Return the value in the last cell, `n - 1`, after `k` seconds. It can be very large, so return it modulo `1000000007`.

## Constraints

- `1 <= n <= 1000`
- `1 <= k <= 1000`
