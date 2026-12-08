Two grids are given: `a` has `n` rows and `m` columns, and `b` has `p` rows and `q` columns. Build a larger grid `c` by stamping a scaled copy of `b` into each cell of `a`. Think of `c` as a grid of blocks, one block per cell of `a`, where each block is the size of `b`. The block at block-row `i` and block-column `j` is `a[i][j]` times `b`, with the entries of `b` in the same positions inside that block.

The result has `n * p` rows and `m * q` columns. Return `c` as a list of rows.

## Constraints

- `1 <= n, m, p, q <= 20`
- `-1000 <= a[i][j] <= 1000`
- `-1000 <= b[k][l] <= 1000`
