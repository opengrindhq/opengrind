Picture a grid of cells with `m` rows and `n` columns. Each cell has a height. After rain falls, water settles in low cells that are walled in. Water moves between cells that share a side (up, down, left or right, never diagonally), and it can only leave the grid over the outer border. A route out of a cell is a path of such steps ending on a border cell. The water level at a cell is the lowest, over all routes out, of the tallest cell on that route (the cell itself included). The cell holds water to that level when it is higher than the cell's own height.

Return the total amount of water the grid holds. Each cell contributes its water depth, since every cell is one unit of area. Cells on the outer border never hold water. If no cell holds water, return 0.

## Constraints

- `m == height_map.length`
- `n == height_map[i].length`
- `1 <= m, n <= 200`
- `0 <= height_map[i][j] <= 2 * 10^4`
