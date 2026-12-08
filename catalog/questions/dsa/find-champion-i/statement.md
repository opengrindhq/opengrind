The tournament has `n` teams, labelled 0 through `n - 1`. Every pair of different teams plays exactly once.

`grid` is an `n` by `n` matrix. For two different teams `i` and `j`, `grid[i][j]` is 1 when team `i` is stronger than team `j`, and 0 when team `j` is stronger than team `i`. A team is not compared with itself.

Strength is transitive: when `a` is stronger than `b` and `b` is stronger than `c`, then `a` is also stronger than `c`.

A team is the champion when no other team is stronger than it. Return the champion.

## Constraints

- `2 <= n <= 100`
- `n` is the number of rows and the number of columns of `grid`.
- `grid[i][j]` is 0 or 1, and `grid[i][i]` is 0.
- For different `i` and `j`, exactly one of `grid[i][j]` and `grid[j][i]` is 1.
- Strength is transitive, as described above.
