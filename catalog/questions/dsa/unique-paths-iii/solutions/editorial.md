## Search every walk, marking cells as used

A walk must cover every walkable cell, so the search has a clear target: a walk counts only if it ends on the finish with every walkable cell visited. Keep a count of cells visited so far, and compare it with the number of walkable cells when the finish is reached.

Start at the start cell, with a count of 1. From each cell, try each neighbour that is on the grid, is walkable and is not already used. Mark the cell as used while the walk stands in it. When every neighbour has been tried, unmark it, so that other branches can use it.

When the walk steps onto the finish, stop that branch. If the count equals the number of walkable cells, the branch is one valid walk and counts as 1. Otherwise it counts as 0. Stopping at the finish is important: a walk cannot pass through the finish and come back, since the finish must be the last cell.

Take the first example, the 3 by 3 grid with the start at the top left and the finish at the bottom right. The search first tries the down move from the start, and that branch finds the walk that goes down the left column, up the middle column and down the right column to the finish. Later, the right move from the start finds the walk along the top row, back along the middle row and across the bottom row. The two walks are the answer, 2.

The grid has at most 20 cells, so a walk is at most 20 steps long, and the search stays small. The time is exponential in the number of walkable cells in the worst case, but a walk stops at the finish and never revisits a cell, so the search finishes quickly at these limits.
