A square grid has `n` rows and `n` columns. Each square holds `0` or `1`. A `0` is an open square you may stand on, and a `1` is a blocked square.

Find a route from the top-left square to the bottom-right square. Each move steps to one of the eight neighbouring squares: up, down, left, right, or diagonally. Every square on the route must be open, including both corner squares.

Return the number of squares on the shortest such route, counting both corners. If no such route exists, return `-1`. In a grid of one square, the start and the end are the same square.

## Constraints

- `n == grid.length`
- `n == grid[i].length`
- `1 <= n <= 100`
- `grid[i][j]` is `0` or `1`
