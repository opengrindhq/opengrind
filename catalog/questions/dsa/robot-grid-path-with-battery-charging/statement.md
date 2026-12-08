A grid has rows and columns of cells. Exactly one cell is the start, marked `S`, and exactly one cell is the destination, marked `T`. Every other cell is either normal, marked `.`, or charging, marked `C`.

A robot starts on `S` and walks one cell at a time up, down, left or right, staying inside the grid. It may pass over any cell, including `S` and `C` again, and its route ends on `T`. There are no walls, so a route always exists.

Every move onto a cell costs as follows. A move onto a charging cell uses one charge and no battery. A move onto any other cell, including `T`, uses no charge and one unit of battery. Every move adds one to the move count.

Find the route that uses the fewest charges. If several do, keep those that use the least battery. If several still tie, take the one with the fewest moves. Return the three totals of that route as a list in the order `[charges, battery, moves]`.

## Constraints

- `1 <= rows <= 300` and `1 <= columns <= 300`, so there are at most 90,000 cells.
- The grid has at least two cells, and every row has the same length.
- Exactly one cell is `S` and exactly one cell is `T`. Every other cell is `.` or `C`.
