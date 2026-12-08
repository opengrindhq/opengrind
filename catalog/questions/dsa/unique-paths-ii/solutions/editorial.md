## Try every route

From the top-left corner, every route is a string of right and down moves. The simplest method tries both moves from each cell, adds up the routes each one finds, and stops at a blocked cell or past the bottom-right corner. It is correct, but the number of routes grows very fast. On a large mostly open grid there are far more routes than can be tried, so this is far too slow. It is only fast enough for small grids.

## Fill a table of counts

Let each cell hold the number of routes that reach it. A free cell gets the count from the cell above it plus the count from the cell to its left, and a blocked cell gets zero. The start gets one, unless it is blocked. Filling the table in reading order means both neighbours are ready before a cell needs them. The time and the space are both O(m × n).

## Keep one row of counts

The table only ever reads the row above and the cell to the left. So one row of counts is enough. Walk the grid row by row. When you reach a free cell, its stored count still holds the value from the row above, and the cell to its left has already been updated for this row. Add them. A blocked cell is set to zero, which also stops the counts from above it.

Walkthrough on the grid `[[0, 0, 0], [0, 0, 1], [0, 0, 0]]`. The top row starts as `[1, 1, 1]`. The second row becomes `[1, 2, 0]`: the first cell has one route from above, the middle cell has two from above and left, and the last cell is blocked. The third row becomes `[1, 3, 3]`. The answer is 3.

The time is O(m × n) and the space is O(n). The answer is at most 2 × 10^9. A cell that lies on some route to the bottom-right corner never holds more than the answer, and a cell with no route to the corner never feeds into it, so ordinary integers are enough.
