A grid has `rows` rows and `cols` columns, both counted from 0. One of its cells is the center: row `r_center`, column `c_center`.

The distance between two cells is the number of steps it takes to walk from one to the other. Each step moves one cell up, down, left or right. So the distance from `(r1, c1)` to `(r2, c2)` is the row gap plus the column gap: `|r1 - r2| + |c1 - c2|`.

Return every cell of the grid once, as a pair `[row, col]`, nearest to the center first. The center itself is included, at distance 0. Cells at the same distance may come in any order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols <= 100`
- `0 <= r_center < rows`
- `0 <= c_center < cols`
