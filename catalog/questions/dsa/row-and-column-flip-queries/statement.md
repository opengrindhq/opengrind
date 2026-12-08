You have a grid with `m` rows and `n` columns. Every cell starts at 0.

You get `queries`, a list processed in order. Each query is `[kind, axis, index]`:

- kind 1 flips a whole line: every 0 in it becomes 1, and every 1 becomes 0.
- kind 2 asks how many cells in a line are 0. Record that count.
- axis 0 means a row and axis 1 means a column.
- index is 1-based: rows count from the top, columns from the left.

Return the recorded counts, in the order the kind 2 queries appear. If there are none, return an empty list.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= len(queries) <= 10^5`
- Each query is `[kind, axis, index]` with kind 1 or 2 and axis 0 or 1.
- `1 <= index <= m` for a row query, and `1 <= index <= n` for a column query.
