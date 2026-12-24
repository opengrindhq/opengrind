You are given a grid of cells, `height_map`. The number in each cell is how high its ground stands, and every cell is one unit square.

Heavy rain falls until no cell can hold any more water. Water flows between two cells that share a side, never diagonally, and it always runs to lower ground or a lower water surface. Nothing stands around the grid, so water that reaches a cell on the outer edge pours off. A cell on the outer edge therefore holds no water.

<figure data-figure="question"></figure>

Return how much water the whole grid holds: the depth of the water in each cell, added up. Return `0` if it holds none.

## Constraints

- `m == height_map.length`, the number of rows
- `n == height_map[i].length`, the number of columns
- `1 <= m, n <= 200`
- `0 <= height_map[i][j] <= 2 * 10^4`
