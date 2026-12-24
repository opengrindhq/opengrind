You are given an `m x n` grid of integers. Each cell holds one of three values:

- `0` is empty land.
- `1` is a building.
- `2` is an obstacle.

You want to build a house on one empty cell. From the house you walk up, down, left or right, one cell at a time. You can only walk on empty land, never through a building or an obstacle.

The distance from the house to a building is the number of steps on the shortest walk to it, counting the last step onto the building. So a building right beside the house is 1 step away.

The picture below shows the first example.

<figure data-figure="question"></figure>

Find the empty cell whose distances to **all** the buildings add up to the least, and return that total. The house must be able to reach every building. If no empty cell can, or there is no empty cell at all, return `-1`.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 50`
- `grid[i][j]` is `0`, `1` or `2`.
- The grid holds at least one building.
