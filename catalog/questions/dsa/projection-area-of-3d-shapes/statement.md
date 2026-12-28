You are given an `n` by `n` grid. `grid[i][j]` is the height of the tower in row `i`, column `j`: that many unit cubes, stacked one on another. A cell with 0 is empty.

The towers cast three flat shadows, one for each direction of light:

- **Top:** the light shines straight down. Every cell that holds a tower shows as one unit square.
- **Front:** the light shines along the rows. The towers of one row stand behind each other, so each row casts one strip, one unit wide.
- **Side:** the light shines along the columns. Each column casts one strip in the same way.

The picture shows the grid of the last example with its three shadows.

<figure data-figure="question"></figure>

A shadow's area is the number of unit squares in it. Return the three areas added together. An empty grid of all zeros casts no shadow, so its answer is 0.

## Constraints

- `n == grid.length == grid[i].length`
- `1 <= n <= 50`
- `0 <= grid[i][j] <= 50`
