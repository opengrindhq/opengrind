You have a grid with `m` rows and `n` columns. Every cell starts at 0. Rows are numbered from 1 at the top, and columns from 1 at the left.

You also get a list of `queries`. Each query is `[kind, axis, index]`:

- `axis` and `index` name one line of the grid. Axis 0 means row `index`, and axis 1 means column `index`.
- If `kind` is 1, flip the line: every 0 in it becomes 1, and every 1 becomes 0.
- If `kind` is 2, count the cells in the line that are 0 now, and record that count.

<figure data-figure="question"></figure>

Process the queries in order. Return the recorded counts in the order they were made. If no query has kind 2, return an empty list.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= len(queries) <= 10^5`
- Each query is `[kind, axis, index]` with kind 1 or 2 and axis 0 or 1.
- `1 <= index <= m` for a row query, and `1 <= index <= n` for a column query.
