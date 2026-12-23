A map has `n` rows and `m` columns. Every cell starts as water. You are given `positions`, a list of operations in order. Each one, `[r, c]`, turns the cell at row `r`, column `c` into land.

Two land cells are in the same island when you can walk from one to the other over land, moving up, down, left or right. Diagonal moves don't count.

Return a list with the number of islands after each operation, in order. A cell may be listed more than once. If it is already land, nothing changes, but its count still goes in the list.

The picture below shows the map after each operation of the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, m <= 1000`
- `1 <= positions.length <= 10^4`
- Each operation is `[r, c]` with `0 <= r < n` and `0 <= c < m`
