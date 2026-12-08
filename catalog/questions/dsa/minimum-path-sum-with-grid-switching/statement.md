You have two grids, `grid1` and `grid2`, of the same size: `rows` rows and `cols` columns. Cell `(r, c)` costs `grid1[r][c]` in the first grid and `grid2[r][c]` in the second.

A path starts at the top-left cell `(0, 0)` of `grid1`. From the cell you are on, you may step right or down within the grid you are in. Each cell you step onto costs its value in that grid. The start cell is charged too, in `grid1`.

You may also switch to the other grid while standing on a cell. A switch costs `switch_cost`. The cell you switch on was already charged in the grid you were in, and you do not pay for it again in the other grid. After the switch you keep stepping right or down in the other grid. You may switch any number of times.

The path must end at the bottom-right cell of whichever grid you are in. Return the smallest total cost of any such path.

## Constraints

- `1 <= rows, cols <= 200`
- `grid1` and `grid2` have the same size
- `0 <= grid1[r][c], grid2[r][c] <= 10^4`
- `0 <= switch_cost <= 10^4`
