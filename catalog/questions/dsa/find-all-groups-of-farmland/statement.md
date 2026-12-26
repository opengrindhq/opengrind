You are given a grid `land` of `m` rows and `n` columns. Each cell is `0` for forest or `1` for farmland.

The farmland is split into groups. Each group is a solid rectangle of farmland cells. No two groups share a side: a farmland cell of one group is never directly above, below, left of or right of a farmland cell of another. Two groups may still touch at a corner.

The picture shows the first example.

<figure data-figure="question"></figure>

Describe a group by its top-left cell `(r1, c1)` and its bottom-right cell `(r2, c2)`, as the list `[r1, c1, r2, c2]`. Rows count from the top and columns from the left, both starting at 0.

Return the description of every group of farmland, in any order. If the grid has no farmland, return an empty list.

## Constraints

- `1 <= m, n <= 300`
- Each cell of `land` is `0` or `1`.
- Every group of farmland is a rectangle.
