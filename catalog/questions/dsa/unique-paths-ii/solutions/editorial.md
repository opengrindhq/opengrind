## Try every route

Without blocked cells, the number of routes depends only on the grid's size. Blocks end that: which routes survive depends on where each block sits.

Ask how many routes run from a cell to the finish. Every such route starts with a move down or a move right. So a cell's count is the count of the cell below plus the count of the cell to its right. The finish has one route. A blocked cell has none, and neither does a step off the grid. `routes(row, col)` asks both cells and adds the answers.

The picture below runs this on a small grid with one block. Each box is a call. Watch the blue cell: it is reached from above and from the left, so everything under it is worked out twice.

<figure data-figure="every-route"></figure>

It is correct, but the answer is a sum of ones from the finish. There are at least as many calls as routes, and an open 17 by 17 grid already has 601,080,390 of them. The time grows as O(2^(m+n)). The calls waiting on each other take O(m + n) space.

## Fill a table of counts

The fix is to count each cell once. Turn the question around: count the routes from the start into each cell.

Every route into a free cell ends with a move down from the cell above or a move right from the cell to its left, never both. So add those two counts. A cell off the grid adds nothing. A blocked cell's count is zero, so nothing passes through it.

Fill the table row by row, left to right, so both cells a sum needs are already done. Watch the top row in the picture below: the cell past the block is free, but no route can get there.

<figure data-figure="table"></figure>

Building each answer from smaller answers already kept is called dynamic programming.

That top row is the first trap. In an open grid, every edge cell has one route, so it is tempting to fill the edges with ones. A block on an edge cuts off every cell past it. On `[[0, 1, 0], [0, 0, 0]]`, ones in the free top cells give 2 routes instead of 1.

The start is the second trap. Its count is 1 only if it is free. On `[[1, 0], [0, 0]]` the answer is 0.

There are `m × n` cells, each one addition, so the time is O(m × n). The table takes O(m × n) space.

## Keep one row of counts

A cell reads only the row above and the cell to its left. So keep one row, `ways`, and write each new row over it, left to right.

When the pass reaches column `col`, `ways[col]` still holds the count from the row above. `ways[col - 1]` was just written, so it holds this row's count to the left. Their sum is the new count.

A blocked cell now needs a write of its own. In the table its zero was there from the start. In one row, the place still holds the count from above, so it must be set to zero. Watch the block in the bottom row of the picture below wipe the count above it.

<figure data-figure="one-row"></figure>

Skipping the block without that write lets routes pass straight through it. On the grid in the picture, that mistake returns 6, but the answer is 4.

The time is still O(m × n), and the space drops to O(n).

One detail for C++ and Java: only the answer is promised to be at most 2 × 10^9. A cell that is cut off from the finish can hold a far larger count. It never adds to the answer, but a signed 32-bit sum there would overflow. So the C++ code keeps unsigned 64-bit counts, which wrap around safely, and Java's `long` wraps too.
