Consider a grid with `m` rows and `n` columns, where every entry is a different integer. A cell counts as special when its entry is the lowest among the entries in its row, and also the highest among the entries in its column.

Collect the entries of all special cells and return them as a list, in whatever order you like. If no cell is special, return an empty list.

## Constraints

- `1 <= m, n <= 50`
- `1 <= matrix[i][j] <= 10^5`
- All values in the matrix are distinct.
