Given an `n` by `n` grid of binary values, make two changes and return the resulting grid.

First, flip each row horizontally, which means reversing it. A row `[1, 1, 0]` becomes `[0, 1, 1]`.

Second, invert the grid, which means every `0` becomes a `1`, and every `1` becomes a `0`. The row `[0, 1, 1]` becomes `[1, 0, 0]`.

Apply the flip to every row first, then invert the whole grid.

## Constraints

- `1 <= n <= 20`
- Each value in the grid is `0` or `1`.
