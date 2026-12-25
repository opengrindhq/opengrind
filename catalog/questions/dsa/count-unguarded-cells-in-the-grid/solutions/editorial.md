## Check each cell against every guard

A guard on the same row or column as a cell doesn't always see it. A wall, or another guard, may stand between them.

The simplest way is to stand in each empty cell and look for a guard. Look down, up, right and left. Each look ends at the first guard or wall, or at the edge of the grid. If any look ends at a guard, that guard sees the cell. If none does, count the cell.

The picture below does this on the first example. Watch where each look ends.

<figure data-figure="cell-by-cell"></figure>

This is correct. A view runs along a straight line, so the way from the cell to the guard is the way back. But compare the two empty cells between the corners of the top row. Both walk back to the same guard, along much the same stretch of row.

One cell's four looks can cover its whole row and column, up to `m + n` cells. So the time is O(m n (m + n)). In a single row of 100,000 cells with its only guard at one end, that is billions of steps. The space is O(guards + walls), for the two sets of positions.

## Walk outward from each guard

One long view covers many cells. If we start at the guard, one walk settles all of them at once.

So keep a grid of marks: 0 for an empty cell, 1 for a guard, 2 for a wall. From each guard, walk in all four directions and write 3 in every cell you pass. Stop at a wall, at another guard or at the edge. At the end, count the cells that still hold 0.

The picture below runs this on the fourth example. Watch what stops each blue view, and what doesn't.

<figure data-figure="view-by-view"></figure>

Working through the grid by acting out the rules like this is called simulation.

### Why it's correct

Each walk passes exactly the cells its guard sees in that direction. Every guard walks all four. So a cell is marked exactly when some guard sees it, and a cell still at 0 is seen by none.

The common mistake is to stop at a cell that is already marked. That feels like saved work, but the first view may have crossed the cell going another way. It says nothing about the cells further along this one. The picture below shows it on the test `marked-stop-trap`.

<figure data-figure="stops-early"></figure>

Forgetting the walls is the other mistake. On the test `wall-trap`, a wall stands right beside the guard. The two cells behind it are not seen, so the answer is 2. A walk through the wall gives 0.

### Cost

It looks as if many guards could mean a lot of walking. But take one cell and one direction, say right. A guard walking right reaches the cell only if nothing stands between them. So it must be the nearest guard on the cell's left, and there is only one of those.

Each cell is therefore walked at most once per direction, four times in all. Setting up the marks takes one step per guard and wall. The time is O(m n + guards + walls), and the grid of marks takes O(m n) space.

Stopping at another guard is what keeps this bound. Walking on through guards gives the same answer, because each guard passed has its own view that way. But in a row packed with guards, every walk would cover the whole row again.
