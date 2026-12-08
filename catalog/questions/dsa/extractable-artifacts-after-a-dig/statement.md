A square site is `n` cells on each side. Rows and columns are numbered from 0 to `n - 1`. Several artifacts are buried in the site. Artifact `i` covers the rectangle whose top-left cell is row `artifacts[i][0]`, column `artifacts[i][1]`, and whose bottom-right cell is row `artifacts[i][2]`, column `artifacts[i][3]`. Both corner cells are part of it.

No two artifacts share a cell, and each artifact covers at most 4 cells.

You dig out some cells, one at a time, and clear the mud from each. Every buried cell that you clear is uncovered. An artifact can be lifted out once all of its cells are uncovered. `dig[j]` is the cell `[row, column]` cleared by the `j`th dig. Each cell appears in `dig` at most once.

Return how many artifacts can be lifted out after all the digs.

## Constraints

- `1 <= n <= 1000`
- `1 <= artifacts.length, dig.length <= min(n^2, 10^5)`
- `artifacts[i].length == 4`
- `dig[i].length == 2`
- Every row and column number is from 0 to `n - 1`.
- `artifacts[i][0] <= artifacts[i][2]` and `artifacts[i][1] <= artifacts[i][3]`
- No two artifacts overlap.
- Each artifact covers at most 4 cells.
- Every cell in `dig` is unique.
