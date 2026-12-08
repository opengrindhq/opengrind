You receive a square grid of size `n x n` whose entries are either `0` (empty) or `1` (thief). At least one cell holds a thief.

Begin at the top-left corner `(0, 0)` and navigate to the bottom-right corner `(n - 1, n - 1)`. At each step, move to a vertically or horizontally neighboring square. You may cross squares that contain thieves.

A square's distance to a thief is the Manhattan distance `|r - rt| + |c - ct|`. Each square on a route (the start and end squares included) has a distance to its nearest thief. The route's safeness score is the smallest of those values.

Find the largest safeness score achievable by any path between the opposite corners.

## Constraints

- `1 <= grid.length == n <= 400`
- `grid[i].length == n`
- `grid[i][j]` is either `0` or `1`
- There is at least one thief in the grid.
