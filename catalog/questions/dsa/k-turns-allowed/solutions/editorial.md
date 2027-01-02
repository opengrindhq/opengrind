## Turn-count table over cells

Counting all the paths across a grid is easy. Here a path only counts if it has few enough turns, and the grid doesn't show which ones do.

The plain way is to walk every path and count its turns. The picture below does it for a 3 by 3 grid with `k = 2`. Four of the six paths stay within the limit.

<figure data-figure="every-path"></figure>

Nothing is missed, but the number of paths explodes. A 50 by 50 grid has more paths than a 28-digit number can count.

### What a cell must know

Many paths share a cell, so we want to count them together there. That works only if the next move does the same thing to all of them.

Watch the two paths below. They stand on the same cell with the same number of turns, yet the same next move adds a turn to only one.

<figure data-figure="same-cell"></figure>

So the cell and the turns are not enough. **We also need the way the path came in. Paths that share all three can be counted as one group.**

### One move

Keep two tables. `right[i][j][t]` counts the paths that came into cell `(i, j)` moving right with `t` turns. `down[i][j][t]` does the same for moving down.

A move right into a cell starts from the cell to its left. Going straight on keeps the number of turns. Turning adds one:

`right[i][j][t] = right[i][j - 1][t] + down[i][j - 1][t - 1]`

The rule for `down` is the same, from the cell above, with the two tables swapped. The picture below works out one cell.

<figure data-figure="one-move"></figure>

### The whole grid

Go row by row, left to right, so both neighbours are ready. A first move has no move before it, so it is never a turn. The code writes the two first moves in before the loop.

Watch the colours: a blue cell feeds its own table, and an orange cell feeds the other one.

<figure data-figure="tables"></figure>

The answer adds up the last cell's counts in both tables, for 0 to `k` turns. Building answers from smaller ones already kept is called dynamic programming.

### Why it's correct

Every path into a cell has one last move and one number of turns. So it is counted in exactly one slot: none is missed, and none is counted twice. Dropping a path over the limit is safe, because its turns never go down.

The limit includes `k` itself. Stopping the last sum one slot early gives 2 in `strict-limit-trap`, where the answer is 3.

<figure data-figure="strict-limit"></figure>

A grid of one cell has no last move, so the code returns 1 for it at the start. A single row or column has one path, with no turns.

Take the remainder at every cell. In `large-max` the true count has 29 digits, far past a 64-bit integer.

### Cost

A path has fewer than `n + m` moves, so it can't make more turns than that. The code keeps slots for 0 to `T` turns, where `T` is the smaller of `k` and `n + m`.

Each of the `n × m` cells fills `T + 1` slots in two tables, with one addition each. That is O(n × m × min(k, n + m)) time, about 500,000 slots at the limits. The space is the same.
