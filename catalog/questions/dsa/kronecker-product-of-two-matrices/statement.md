You are given two grids of integers. `a` has `n` rows and `m` columns, and `b` has `p` rows and `q` columns.

Return their Kronecker product: a larger grid `c`, made of blocks. Each entry of `a` has one block, and the blocks are laid out the way the entries of `a` are. Each block is the size of `b`. The block for `a[i][j]` holds every value of `b` times `a[i][j]`, each in the same place as in `b`.

The picture below shows the first example. Each entry of `a` has the same tint as its block.

<figure data-figure="question"></figure>

So `c` has `n * p` rows and `m * q` columns. Return it as a list of rows.

## Constraints

- `1 <= n, m, p, q <= 20`
- `-1000 <= a[i][j] <= 1000`
- `-1000 <= b[k][l] <= 1000`
