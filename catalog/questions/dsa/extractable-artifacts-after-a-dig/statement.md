A square site has `n` rows and `n` columns of cells, numbered from 0. Some artifacts are buried in it.

Artifact `i` is a rectangle of cells, given as `artifacts[i] = [r1, c1, r2, c2]`. Its top-left cell is row `r1`, column `c1`. Its bottom-right cell is row `r2`, column `c2`. Both of those cells belong to the artifact. Each artifact covers at most 4 cells, and no two share a cell.

You dig out some cells. `dig[j] = [row, column]` is one cell that has been dug, and no cell is listed twice. A dug cell may have nothing under it.

An artifact can be lifted out only when every one of its cells has been dug. Return how many artifacts can be lifted out after all the digs.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `1 <= artifacts.length, dig.length <= min(n^2, 10^5)`
- `artifacts[i].length == 4`
- `dig[j].length == 2`
- Every row and column number is from 0 to `n - 1`.
- `r1 <= r2` and `c1 <= c2` for every artifact.
- No two artifacts share a cell.
- Each artifact covers at most 4 cells.
- No cell appears in `dig` twice.
