You are given a square grid of `n` rows and `n` columns. A `0` is an open square and a `1` is a blocked one.

Find a route from the top-left square to the bottom-right square. Each move goes to one of the eight neighbouring squares: up, down, left, right or diagonal. Every square on the route must be open, including the first and the last.

<figure data-figure="question"></figure>

Return the number of squares on the shortest route, counting both corners. If there is no route, return `-1`. In a grid of one open square, that square is the whole route, so the answer is `1`.

## Constraints

- `n == grid.length`
- `n == grid[i].length`
- `1 <= n <= 100`
- `grid[i][j]` is `0` or `1`
