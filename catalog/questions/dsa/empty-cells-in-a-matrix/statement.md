A square matrix has `n` rows and `n` columns, numbered from 0. At the start, every cell is empty.

You are given a list of tasks, done in order. The first task is row `rows[0]` and column `cols[0]`, the second is row `rows[1]` and column `cols[1]`, and so on. A task writes 0 in every cell of its row and every cell of its column. A cell that already holds 0 stays 0.

The same row or column can appear in more than one task.

After each task, count the cells that are still empty. Return these counts as a list, one for each task, in task order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `1 <= len(rows) == len(cols) <= 10^5`
- `0 <= rows[t] < n` and `0 <= cols[t] < n`
- A count can be close to `10^10`, so it needs a 64-bit integer.
