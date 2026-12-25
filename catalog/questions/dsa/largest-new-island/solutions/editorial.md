## Walk from every free cell

A new island can take any shape, so there seem to be far too many shapes to try. But most of the choice is made for you.

Call a water cell *free* when none of the eight cells around it is land. Only free cells can be part of the new island. The land never changes, so which cells are free is settled before you choose anything.

Free cells joined by sides form a group. Every cell of a group can be used together, so the largest island is the largest group. The picture below shows this on the second example. Watch the two sides of the land.

<figure data-figure="groups"></figure>

Each group is a connected component of the free cells. The simplest way to measure one is to start a walk from every free cell. Step up, down, left or right onto free cells and count what you reach. Before each step, look at all eight cells around the next one to see if it is free.

### Why it's correct

A walk reaches every free cell joined to its start, and no other. So its count is the size of that group. Every group has a cell to start from, so the largest is found.

### Cost

For `m` rows and `n` columns, time is O((m·n)²). A group of `k` cells is walked `k` times. On 300 by 300 open water, that is 90,000 walks of 90,000 cells, which is far too slow.

Space is O(m·n), for the cells one walk has seen.

## Rule out cells near land, then walk each group once

Every walk in a group finds the same cells. So one walk is enough, if the scan never starts in that group again.

Keep a table called `free`, and fill it from the land. Every water cell starts as true. For each land cell, set it and the eight cells around it to false. This replaces looking around every cell again and again.

Then scan the table. A true cell starts a walk. Each cell the walk takes turns false, so no later walk can start there. The walk keeps its waiting cells on a stack, a list where the last cell added is the first taken off. This is a flood fill.

The picture below scans a small grid. The land has already ruled out its cells. Watch the group turn false in one step.

<figure data-figure="scan"></figure>

The next picture looks inside that one step. It follows the stack through the group, one cell at a time.

<figure data-figure="one-walk"></figure>

### Why it's correct

The scan meets each group at one cell first, and that cell is still true. The walk from it takes the whole group. So every group is counted exactly once, and `best` keeps the largest.

The common slip is to rule out only the four cells beside land. The picture below shows what that lets in. The test `corner-touch` catches it: 6 instead of 5.

<figure data-figure="corner-missed"></figure>

Joining is different: it works by sides only. In the test `diagonal-gap`, two groups of 4 cells meet at a corner. Walking across it would give 8, but the answer is 4.

Keep `free` apart from the input. If you write ruled-out cells into the grid as land, the loop over land cells takes them for land and rules out their neighbours too. If no cell is free, no walk starts and `best` stays 0.

### Cost

Time is O(m·n). Each land cell writes at most nine cells. Each free cell goes on the stack once and looks at four sides.

Space is O(m·n), for the table and the stack. A recursive walk could go tens of thousands of calls deep on a long winding group and run out of call stack. The explicit stack avoids that.
