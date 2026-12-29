You are given a `grid` of 0s and 1s. Cover every 1 with exactly three rectangles, and make their total area as small as you can.

<figure data-figure="question"></figure>

- The sides of a rectangle run straight up and down or straight across, along the edges of the cells.
- Each rectangle covers at least one cell. It may cover 0s too.
- No cell lies in two rectangles. They may touch along an edge.
- A rectangle's area is the number of cells it covers.

Return the smallest possible sum of the three areas.

## Constraints

- `1 <= grid.length, grid[i].length <= 30`
- Every row has the same length.
- Each cell is `0` or `1`.
- The grid holds at least three 1s.
