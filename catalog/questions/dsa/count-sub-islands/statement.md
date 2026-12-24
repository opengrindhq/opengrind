You get two grids of the same size, `grid1` and `grid2`. Each cell holds `1` for land or `0` for water. Two land cells belong to the same island when one is directly above, below, left or right of the other. Cells that touch only at a corner are not joined.

An island in the second grid is a sub-island when every one of its cells is also land in the first grid. It may cover only part of an island there.

Return the number of sub-islands in the second grid. If there are none, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `m == grid1.length == grid2.length`
- `n == grid1[i].length == grid2[i].length`
- `1 <= m, n <= 500`
- every cell of both grids is `0` or `1`
