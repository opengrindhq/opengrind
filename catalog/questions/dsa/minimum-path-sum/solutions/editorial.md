## Try every route

A cheap cell can lead to expensive ones, and you can't tell from where you stand. The picture below always steps to the smaller value it can reach. It ends with the wrong total.

<figure data-figure="cheaper-step"></figure>

So no move is safe to pick on its own. Try them all instead.

Ask for the smallest total from a cell to the finish. Every route from there starts with a move down or a move right. So the total is the cell's own value, plus the smaller of the totals from those two cells. On the bottom row or in the last column, only one move is left. At the finish there is nothing more to add. `walk(r, c)` does exactly this.

The picture runs it on the same grid. Watch the blue cell: it is asked from above and from the left, so it is worked out twice.

<figure data-figure="every-route"></figure>

This is correct, because every route is tried. But the calls grow with the number of routes, which is O(2^(rows + cols)) time. A grid of 200 by 200 would never finish. The calls waiting on each other take O(rows + cols) space.

## Keep the cheapest totals one row at a time

A cell's smallest total never changes, however a route got there. So work it out once and keep it.

Turn the question round, and ask for the smallest total from the start into each cell. The last move into a cell came from above or from the left. So its total is its own value plus the smaller of those two totals. The top row has only a cell to the left, and the left column only a cell above.

Go row by row, left to right. Then both totals a cell needs are ready before it asks for them. In the picture, each purple total takes the smaller of the blue and orange ones. An arrow shows which.

<figure data-figure="totals"></figure>

Building each answer from smaller answers already kept is called dynamic programming.

### Why nothing is missed

Every route into a cell passes through one of the two cells before it. Each of those totals is already the smallest possible. So the smaller one, plus the cell's own value, can't be beaten.

This is where the cheaper-step rule went wrong. It compared the next two values. Here we compare whole totals, so an expensive cell later on is always counted.

### One row is enough

A total reads only the row above and the place to its left. So keep one row, `best`, and write each new row over the old one.

When the loop reaches column `c`, `best[c]` still holds the total from above. `best[c - 1]` was just written, so it holds the total from the left. In the picture, a total is crossed out once it is written over.

<figure data-figure="one-row"></figure>

Going right to left breaks this: `best[c - 1]` would still hold a total from the row above.

The edges are the other trap. On `[[2], [9], [1], [6]]` no cell has anything to its left. Treating that missing total as 0 would make it look like the cheaper way in.

### Cost

Each cell takes one comparison and one addition at most, so the time is O(rows × cols). Only one row of totals is kept, so the space is O(cols).
