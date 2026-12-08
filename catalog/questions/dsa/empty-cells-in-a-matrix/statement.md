A square matrix has `n` rows and `n` columns. At the start every cell is empty.

You get tasks in order. Task `t` gives a row `rows[t]` and a column `cols[t]`. Every cell in that row and every cell in that column becomes 0, so it is no longer empty. A cell that already holds 0 stays 0.

After each task, count the cells that are still empty. Return the list of these counts, one per task, in task order. Rows and columns are numbered from 0. A cell is empty only if it holds no value.

## Constraints

- `1 <= n <= 10^5`
- `1 <= len(rows) == len(cols) <= 10^5`
- `0 <= rows[t] < n` and `0 <= cols[t] < n`
- Each count can be up to `10^10`, so it needs a 64-bit integer.
