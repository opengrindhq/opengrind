A grid holds explosives in its cells. Each cell is empty (0), an inactive bomb (1), or an active bomb (2).

Every minute, each active bomb explodes, and each bomb directly above, below, left or right of an exploding bomb becomes active. Those new active bombs explode in the next minute. Empty cells do nothing. Each bomb explodes once.

Active bombs explode in minute 1. Return the minute in which the last bomb explodes. Return 0 if the grid has no bombs. Return -1 if some bomb never explodes.

## Constraints

- `1 <= rows <= 300` and `1 <= cols <= 300`, where rows is the number of rows and cols the number of columns
- each cell is 0, 1 or 2
