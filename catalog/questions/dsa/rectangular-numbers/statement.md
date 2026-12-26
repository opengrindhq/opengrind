Given a positive integer `n`, build a square grid of side `2 * n - 1`. Rows and columns are numbered from 0.

Each cell holds `n` minus the number of steps from that cell to the closest side of the square. A cell on the outer edge is 0 steps away, so it holds `n`. The next layer in holds `n - 1`, and so on, until the centre cell, which holds 1.

<figure data-figure="question"></figure>

Return the grid as a list of rows, top row first.

## Constraints

- `1 <= n <= 100`
