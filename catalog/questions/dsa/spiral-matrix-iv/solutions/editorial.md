## Take the top row and turn the rest

Write the cells in spiral order first, then drop the values into them. Take the top row. Turn what is left a quarter turn anticlockwise, so its right side becomes the new top row, and repeat. Each round gives the next stretch of the spiral.

Turning costs time. A grid of `m` by `n` cells loses a row per round and copies what is left each time, so the work is O(m * n * min(m, n)) time and O(m * n) space. The copying grows with the smaller side, so the next approach is the one to learn.

## Fill ring by ring

The outside of the grid is one ring: the top row, the right column, the bottom row and the left column. Walk it clockwise from the top-left cell, then move the four edges inward by one and walk the next ring. Each cell is written once, so the work is O(m * n) time and space.

Take a 3 by 4 grid with the list `5, 6, 7, 8, 9, 10, 11`. The first ring is the top row (5, 6, 7, 8), then the right side going down (9, 10), then the bottom row going left (11). The list ends there, so the rest of the grid keeps -1:

```
5  6  7  8
-1 -1 -1 9
-1 -1 11 10
```

Single rows and single columns are their own last ring. Walk their edges once, not twice.

Only the cells a value reaches are written. A cell that the list never reaches keeps -1.
