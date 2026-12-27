You are given a grid. Each cell is one of three things:

- `0`: an empty cell,
- `1`: an inactive bomb,
- `2`: an active bomb.

In every minute, starting with minute 1, all active bombs explode together. Each inactive bomb directly above, below, left or right of one becomes active, and explodes in the next minute. A bomb explodes only once.

The picture shows the grid of example 4.

<figure data-figure="question"></figure>

Return the minute in which the last bomb explodes.

- If the grid has no bombs, return `0`.
- If some bomb never explodes, return `-1`.

## Constraints

- `1 <= rows <= 300` and `1 <= cols <= 300`, where rows is the number of rows and cols the number of columns
- each cell is `0`, `1` or `2`
