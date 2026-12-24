## Flood each island once and check every cell

One land cell can't tell you whether its island is a sub-island. The rest of the island may run over water in the first grid.

A tempting shortcut checks only the first cell the scan finds. The picture below runs it on test `gap-in-middle`, where the second grid is one island of three cells. Rows and columns count from zero.

<figure data-figure="first-cell"></figure>

The first cell passes, so the shortcut adds one. The middle cell is water in the first grid, but nobody looks.

A sub-island needs every cell to be land in the first grid. So a single water cell is enough to fail it. To find that cell, or to know there is none, we must visit the whole island.

We have to visit the whole island anyway, to avoid counting it twice. So do both jobs in one walk:

1. Scan the second grid cell by cell. Land not seen yet starts a new island.
2. Walk that island. Mark each cell as seen, and look at the same place in the first grid.
3. If no cell was water there, add one to the count.

The picture below runs this on the last example, one scanned cell at a time. Watch the grid called `seen`. A whole island turns true at once, and the scan skips its other cells later.

<figure data-figure="scan"></figure>

### Walk one island

Visiting everything joined to a start cell is called a flood fill. It needs a list of cells still to visit. We use a stack, a list where the last cell added is the first taken off.

Take a cell off and check it in the first grid. Then look above, below, left and right of it in the second grid. Mark any unseen land there, and put it on the stack. When the stack is empty, the island is done.

The picture below shows the same run, one land cell at a time. Watch `is_sub` on the right-hand island. It turns false in the middle, and the land cell after it can't turn it back.

<figure data-figure="walk"></figure>

Following one path as far as it goes before turning back is a depth-first search. A queue in place of the stack works too.

### Why it is correct

The scan reaches some cell of every island first. The walk from there reaches all of that island and nothing else. So each island is judged once, on all of its cells.

The near-miss is to stop the walk at the first water cell, since the answer is already no. The cells after it stay unmarked, and the scan takes them for a new island. On test `bad-cell-first` that returns 1, but the answer is 0.

### Cost

For `m` rows and `n` columns, the time is O(m × n). The scan reads each cell once. Each land cell goes on the stack once and checks four sides.

The space is O(m × n), for the `seen` marks and the stack.

A recursive walk uses the same space, but it makes one nested call for each cell of a long path. One island in the tests winds through about 50,000 cells, which can overflow the call stack. So the code keeps its own.
