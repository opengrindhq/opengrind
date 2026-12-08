You get two grids of the same size. Each cell holds `1` for land or `0` for water. Two land cells belong to the same island when they touch along a side, up, down, left or right. Cells outside the grid count as water.

An island in the second grid is a sub-island when every one of its cells is also land in the first grid. The cells may sit in a bigger island of the first grid, but they must all be land there.

Return the number of islands in the second grid that are sub-islands.

## Constraints

- `m == grid1.length == grid2.length`
- `n == grid1[i].length == grid2[i].length`
- `1 <= m, n <= 500`
- every cell of both grids is `0` or `1`
