A map has `n` rows and `m` columns. Every cell starts as water. You are given `positions`, a list of operations in order. Each row `[r, c]` turns the cell at row `r`, column `c` into land. Two land cells belong to the same island when they touch horizontally or vertically.

After each operation, count the islands. If the cell is already land, the operation changes nothing and the count stays the same.

Return a list with one count for each operation, in order.

## Constraints

- `1 <= n, m <= 1000`
- `1 <= positions.length <= 10^4`
- Each row is `[r, c]` with `0 <= r < n` and `0 <= c < m`
