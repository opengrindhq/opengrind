## Try every route

There are far too many routes to list: a 16 by 16 grid has 155,117,520.

Ask how many routes run from a cell to the finish. Every such route starts with a move down or a move right. So a cell's count is the count of the cell below plus the count of the cell to its right. The finish has one route: stop there. `routes(row, col)` asks both cells and adds the answers.

The picture below runs this on a 3 by 3 grid. Each box is a call, with the routes it found. Watch the blue cell in the middle: it is reached from above and from the left, so everything under it is worked out twice. Each green box is the finish, and the start's answer counts them.

<figure data-figure="every-route"></figure>

It is correct, but the answer is a sum of ones from the finish, so there are at least as many calls as routes. The time grows as O(2^(m+n)). The calls waiting on each other take O(m + n) space.

## Table of route counts

The fix is to count each cell once. Turn the question around: count the routes from the start into each cell.

Every route into a cell ends with a move down from the cell above or a move right from the cell to its left, never both. So add those two counts. The top row and the left column have one route each: straight along the edge, since no move goes up or left.

Fill the table row by row, left to right, so both cells a sum needs are already done. Watch the purple cell take the blue cell above plus the orange cell to its left.

<figure data-figure="table"></figure>

Building each answer from smaller answers already kept is called dynamic programming.

The trap is the edges. Leaving the left column at zero undercounts every cell to its right: a grid of 2 rows and 4 columns then gives 3 routes instead of 4.

There are `m × n` cells, each one addition, so the time is O(mn). The table takes O(mn) space.

## One row of counts

A cell reads only the row above and the cell to its left. So keep one row, `row`, and write each new row over it.

When the pass reaches column `c`, `row[c]` still holds the count from the row above. `row[c - 1]` was just written, so it holds this row's count to the left. Their sum is the new count. In the picture below, a count from above is crossed out once it is written over: no later cell reads it.

<figure data-figure="one-row"></figure>

Filling right to left would read the old row's count on the left. The time is still O(mn), and the space drops to O(n).

## Count the orders of moves

Every route makes `m - 1` downs and `n - 1` rights; only their order differs. The picture below writes out the six routes of the 3 by 3 grid. Each has two downs among four moves, in a different pair of places.

<figure data-figure="orders"></figure>

So a route is fixed by choosing which moves are downs. Of `total = m + n - 2` moves, `k` go along the shorter side. The answer is the number of ways to choose `k` places out of `total`: the binomial coefficient C(total, k).

Build it a factor at a time: pass `i` multiplies `ways` by `total - k + i`, then divides by `i`. For 3 by 3, `total` is 4 and `k` is 2: 1 × 3 / 1 = 3, then 3 × 4 / 2 = 6.

After pass `i`, `ways` is C(total - k + i, i), the route count of a smaller grid. So it is a whole number, and each division is exact. Dividing before multiplying loses that.

The loop runs `min(m, n) - 1` times: O(min(m, n)) time and O(1) space. The product before a division can pass 32 bits even when the answer fits, so C++ and Java keep it in a 64-bit integer.
