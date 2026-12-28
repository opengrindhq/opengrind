A robot walks on a grid. One cell is its start, marked `S`, and one cell is its destination, marked `T`. Every other cell is either normal, marked `.`, or charging, marked `C`.

The robot moves one cell at a time, up, down, left or right, and stays inside the grid. It may enter any cell, more than once if it likes. Its route ends on `T`. There are no walls, so a route always exists.

The cost of a move depends on the cell it enters:

- A move onto a charging cell uses one charge and no battery.
- A move onto any other cell, `T` included, uses one unit of battery and no charge.

Every move, onto any cell, also adds one to the move count.

Find the route that uses the fewest charges. If several tie, take the one that uses the least battery. If they still tie, take the one with the fewest moves.

Return that route's three totals as a list, in the order `[charges, battery, moves]`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, columns <= 300`
- The grid has at least two cells, and every row has the same length.
- Exactly one cell is `S` and exactly one is `T`. Every other cell is `.` or `C`.
