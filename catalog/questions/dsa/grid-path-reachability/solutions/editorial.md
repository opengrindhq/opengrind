## Try every route

A robot that moves only right and down has many possible routes, and obstacles cut most of them off. We need to know whether even one gets through.

The simplest way is to try them all. Stand on a cell and search from the cell below. If that fails, search from the cell to the right. An obstacle, or a step off the grid, is a dead end. Landing on the target means true.

The picture below runs this on the fourth example, where the target is cut off. Watch the blue cell: two different moves lead into it, and the search under it runs again each time.

<figure data-figure="every-route"></figure>

It is correct, because every route is a string of down and right moves, and the search skips one only after an earlier route has worked. Going back to try the other move matters. A robot that always moves right when it can gets stuck on the first example, in row 1, column 3.

But the repeats multiply. In an open area, each step back from the edge can double the searches under it. The time can grow as O(2²ⁿ), since a route has up to 2n − 2 moves with two choices each. The calls waiting on each other take O(n) space. On a 100 by 100 grid with a large open area that leads nowhere, it doesn't finish in time.

## Fill a reachability table

A cell fails or works the same way no matter how the robot came to it. So turn the question around, and ask it once for each cell: can the robot get here from the start?

The last move into a cell comes from the cell above or the cell to its left. There is no other way in. So a flat cell is reachable when at least one of those two is reachable. The start is reachable with no move, and an obstacle never is.

Going row by row, left to right, both of those cells are already worked out. Saving each answer so that later cells can read it is called dynamic programming.

The picture below fills the table for a grid whose only route turns twice. Watch cell 2, 0: it is flat, but nothing leads into it.

<figure data-figure="reach"></figure>

### Why it's correct

Each cell reads only answers that are already settled, and the two cells it reads cover every possible last move. So no route is missed, and no false one is added.

The trap is asking whether a neighbour is flat, when the question is whether it is reachable. Take three rows: all 1s, all 0s, then all 1s. In the last row, the target has a flat cell to its left, so the near-miss returns true. But the robot can't cross the middle row, and the answer is false.

### Cost

There are n² cells, and each one reads two others, so this takes O(n²) time. The table holds one answer for each cell, which is O(n²) space. Each row reads only itself and the row above, so one row of answers would be enough.
