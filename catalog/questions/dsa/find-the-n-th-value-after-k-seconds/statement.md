You are given two whole numbers, `n` and `k`.

Begin with `n` cells, numbered from `0` to `n - 1`, and every cell holds `1`. Each second, all cells are replaced at the same time. A cell becomes the total of itself and every cell to its left.

So after one second, cell `0` is still `1`, cell `1` holds `1 + 1` and cell `2` holds `1 + 1 + 1`, and so on.

Once `k` seconds have passed, return the value in the last cell, `n - 1`, modulo `1000000007`.

## Constraints

- `1 <= n <= 1000`
- `1 <= k <= 1000`
