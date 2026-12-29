A tournament has `n` teams, numbered `0` to `n - 1`. Any two teams can be compared, and one of them is always the stronger.

You are given the results as an `n` by `n` matrix, `grid`. For two different teams `i` and `j`, `grid[i][j]` is `1` if team `i` is stronger than team `j` (team `i` beats team `j`), and `0` if team `j` is stronger. A team is not compared with itself, so `grid[i][i]` is `0`.

The results never contradict each other: if `a` is stronger than `b`, and `b` is stronger than `c`, then `a` is stronger than `c`.

The champion is the team that no other team is stronger than. There is always exactly one. Return its number.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `grid` has `n` rows and `n` columns.
- `grid[i][j]` is `0` or `1`, and `grid[i][i]` is `0`.
- For different `i` and `j`, exactly one of `grid[i][j]` and `grid[j][i]` is `1`.
