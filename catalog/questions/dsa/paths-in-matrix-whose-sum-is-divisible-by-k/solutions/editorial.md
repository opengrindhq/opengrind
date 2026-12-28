## Walk every route

Whether a route counts depends on its whole sum, and that isn't known until the last cell. So we can't tell early which routes will count.

The simplest way is to walk them all. Follow each route to the end, add up its cells, and count it if `k` divides the sum.

The picture below does this on a three by three grid with `k = 3`. Green rows leave nothing over, so they count.

<figure data-figure="every-route"></figure>

It is correct, because no route is skipped. But the number of routes explodes. This grid has 6, and a 20 by 20 grid has about 35 billion. A route has up to `m + n` cells, so the time is that number of routes times `m + n`. The space is O(m + n), for the route being walked.

## Count routes for each remainder

Look at the "leaves" column in that table. There are six different sums, but only three remainders. Do we need the sums at all?

Take the middle cell. One route reaches it with 8, another with 11. Both leave 2 when divided by 3. The picture below carries both on to the end.

<figure data-figure="same-remainder"></figure>

The two routes add the same numbers from here on, so their remainders always match. Either both count at the end or neither does. **Routes that reach a cell with the same remainder can be counted together.** At the middle cell, "two routes leave 2" is all we need to remember.

So each cell keeps `k` counts: how many routes reach it leaving 0, leaving 1, and so on up to `k - 1`.

A route enters a cell from above or from the left. The cell's value then moves the route's remainder on by `value % k`, wrapping round at `k`. Read that backwards to fill a cell. A route that leaves `r` here must have left `(r - value) % k` before. Look up that count above and to the left, and add the two.

In the picture below, each cell holds its three counts, for remainders 0, 1 and 2 in that order. The table works out the green cell. Watch the middle cell: one route from above and one from the left join into a count of 2.

<figure data-figure="fill"></figure>

The answer is the first count in the last cell, 3. This is dynamic programming: each cell is worked out from cells already filled.

### Why it's correct

Every route into a cell comes through exactly one neighbour, above or left. So adding the two counts misses no route and counts none twice. The first cell starts it off with one route, which leaves the first cell's own value modulo `k`.

Three slips break this:

- **Starting the first cell at remainder 0.** Its own value is then lost. On `[[2, 3]]` with `k = 5` the code returns 0, but the answer is 1.
- **Moving the remainder the wrong way.** Looking up `(r + value) % k` returns 1 on the three by three grid in the pictures, not 3.
- **Leaving out the modulo on the counts.** A 20 by 20 grid of zeros with `k = 1` has 35,345,263,800 routes. The answer must be that number modulo `10^9 + 7`, which is 345,263,555.

### Cost

Each of the `m × n` cells fills `k` counts, with one addition each, so the time is O(m · n · k). At the limits that is 2.5 million additions.

A cell looks only at the row above and at the cell to its left. So the code keeps one finished row and the row being filled, `k` counts for each column. The space is O(n · k).
