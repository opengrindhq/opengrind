You are given a square grid with `N` rows and `N` columns, where `N` is the length of `grid`. Each cell holds `0` or `1`.

A `0` cell is free to enter. A `1` cell is a door, and entering it spends your only key. The key works once, so after it is spent every further door is closed to you.

You start on the top-left cell and may move only right or down, one cell at a time. Standing on the top-left cell counts as entering it, so a door there also spends the key.

Return `true` if you can reach the bottom-right cell, and `false` otherwise.

## Constraints

- `1 <= N <= 100`
- Every cell is `0` or `1`
