## Try every path

One grid may be cheap here and the other cheap further on. When you decide to switch, you can't yet see whether the fee will pay for itself.

So make no guess. From each cell there are up to four ways on: down or right, and for each, stay in the grid or switch first. `walk(r, c, side)` asks all of them for the least cost to the end. It takes the smallest answer and adds its own cell.

The picture below runs this on the first example. Blue boxes stand in grid 1 and orange boxes in grid 2. Watch the last column of boxes: they are all the same cell.

<figure data-figure="every-path"></figure>

No path is skipped, so the answer is right. But every step can split four ways, so the time is O(4^(rows + cols)). Two grids of 200 by 200 would never finish. The calls waiting on each other take O(rows + cols) space.

## Keep two totals for every cell

The end was asked for eight times and only had two answers. So work out each answer once and keep it. It is easier to turn the question round: what is the least cost to get from the start to this cell?

It is tempting to keep one total for each cell, the cheaper of the two grids. The next picture tries that on the fourth example. Watch the middle cell of the bottom row, where 13 is crossed out for 12.

<figure data-figure="one-total"></figure>

The 13 was dearer, but it was the better place to be. It had already paid for the switch that the last step needed. So a cell alone does not say enough. The grid you stand in decides what the next cells cost.

Keep both totals, then. Being in grid 1 on a cell can happen in two ways:

- **Arrive in grid 1.** Take the smaller of grid 1's totals above and to the left, and add this cell's value in grid 1.
- **Switch here.** Take the cost of arriving in grid 2, and add the switch cost. The cell is already paid for.

Keep the smaller. Grid 2 works the same way. The picture runs it on the same grids. Watch the 13 again: this time it stays, and the last step uses it.

<figure data-figure="two-totals"></figure>

Building each answer from smaller answers already kept is called dynamic programming. Here each answer belongs to a cell and a grid together.

### Why nothing is missed

Take the best path that stands on a cell in grid 1. Either it stepped onto the cell in grid 1, or it switched on it. If it stepped, it came from above or from the left, in grid 1. Both of those totals are already the smallest possible. If it switched, it first arrived in grid 2, and that total is known too. Switching twice on one cell only adds fees.

The start needs care. The path begins in grid 1, so grid 2 can only be reached there by paying for a switch. On `[[7]]` and `[[3]]`, starting in grid 2 for free would return 3. The answer is 7.

### Cost

Each cell takes a few additions and comparisons, so the time is O(rows × cols). A cell reads only the row above and the cell to its left. So the code keeps two rows of totals for each grid, the one above and the one being filled, and the space is O(cols).
