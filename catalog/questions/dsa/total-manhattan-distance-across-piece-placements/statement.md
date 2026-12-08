A grid has `m` rows and `n` columns of cells. Choose `k` of the cells and put one identical piece on each. Every such choice is a valid arrangement, and no cell holds more than one piece.

The Manhattan distance between cells `(x1, y1)` and `(x2, y2)` is `|x1 - x2| + |y1 - y2|`.

Return the total of the Manhattan distances between all pairs of pieces, taken over every valid arrangement. Because this total can grow large, report it modulo 10^9 + 7.

## Constraints

- `1 <= m, n <= 10^5`
- `2 <= m * n <= 10^5`
- `2 <= k <= m * n`
