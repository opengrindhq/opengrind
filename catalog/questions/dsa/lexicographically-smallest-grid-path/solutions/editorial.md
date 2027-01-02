## Go right first, back up when stuck

The order of the routes is the easy part. From any cell, right keeps the row and down makes it larger. So right always gives the smaller next cell. The hard part is that going right can lead into a dead end.

The simplest fix is to walk, and back up when stuck. At every cell try right first. If that leads nowhere, try down. If both fail, step back and take the cell off the route.

Routes are tried from smallest to largest this way. So the first one to reach the finish is the answer. This is a depth-first search.

The picture below walks a small grid with one wall. Watch cell `1, 1`, just above the wall.

<figure data-figure="back-up"></figure>

It is a dead end, and the walk finds that out twice: once from above and once from the left. Here that costs one extra visit. In a large blocked area there are many ways into each cell, and every way in searches it again.

In the worst case the work doubles with each step, which is O(2^(N+M)) time. The route and the calls hold at most `N + M - 1` cells, so the space is O(N+M). On the larger tests, 400 by 400, this runs out of time.

## Mark what reaches the finish, then walk

Whether a cell is a dead end doesn't depend on how you got there. It depends only on what lies to its right and below it. So work it out once for every cell, before walking.

An open cell can reach the finish if the cell to its right can, or the cell below it can. Both answers must be ready first. So start at the finish and go back: bottom row first, and each row from right to left. Keeping an answer for each cell, built from answers already known, is called dynamic programming.

The picture below fills the marks for a grid with a dead end in its top-right corner. Watch for the one open cell that is marked false.

<figure data-figure="reach"></figure>

If the start is false, there is no route, so return `[[-1, -1]]`. Otherwise walk from the start. Go right when the cell to the right is true, and down when it isn't.

<figure data-figure="walk"></figure>

### Why it is correct

The walk never gets stuck. A true cell that isn't the finish has a true cell to its right or below it, and the walk steps onto one of those.

The result also comes first. The walk goes down only when no route to the finish continues to the right. So at every cell it takes the smallest next cell that any full route could take.

Two near misses skip the marks. One goes right whenever the next cell is open. On `dead-end-corner`, the grid above, it gets stuck in the corner. Another looks one cell ahead and skips a cell whose own two moves are blocked. That isn't enough, because dead ends spread. On `dead-end-twice`, the first grid, the top-right cell has an open cell below it, and that cell leads nowhere.

### Cost

Each cell is marked once, from two others, so the marks take O(N·M) time. The walk adds `N + M - 2` steps at most. The marks take O(N·M) space.
