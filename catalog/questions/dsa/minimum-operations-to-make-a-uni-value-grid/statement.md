You are given `grid`, a grid of integers with `m` rows and `n` columns, and an integer `x`. In one move you pick one cell and add `x` to it, or subtract `x` from it. You may pick the same cell many times.

<figure data-figure="question"></figure>

Return the fewest moves that make every cell hold the same value. You choose the value. It can be any integer.

If no moves can make all the cells equal, return `-1`.

## Constraints

- `1 <= m`, `1 <= n` and `m * n <= 10^5`
- `1 <= x <= 10^4`
- `1 <= grid[i][j] <= 10^4`
- Values may repeat, and they come in any order.
