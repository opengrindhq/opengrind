You are given a square grid with `n` rows and `n` columns. An open cell holds a positive integer, its value. A blocked cell holds `-1`. Different open cells can hold the same value, and each one counts.

You can move from an open cell to the open cell directly above, below, left or right of it. You can never enter a blocked cell or move diagonally. One open cell can reach another if some series of moves leads there.

The remoteness of an open cell is the sum of the values of all open cells it can't reach. The remoteness of a blocked cell is 0.

Return the sum of the remoteness of every cell in the grid.

The picture shows the last example. The 5 can reach no other cell, so its remoteness is 1 + 8 + 3 + 2 + 6 = 20.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 200`
- `grid[i][j]` is `-1` or an integer from `1` to `10^4`.
