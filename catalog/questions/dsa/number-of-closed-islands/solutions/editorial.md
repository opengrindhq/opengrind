## Mark edge land first, then count what is left

One land cell can't tell you whether its island is closed. The island may wander off and reach the edge somewhere else.

A tempting shortcut judges an island by the first cell the scan finds. If that cell is not on the edge, the shortcut calls the island closed. The picture below runs it on test `border-hook`. Rows and columns count from zero.

<figure data-figure="first-cell"></figure>

The first cell is inside the grid, but the last one is on the left edge. To judge an island, you need all of its cells.

You could follow each island to its end and check every cell for the edge. That works. But there is a way that needs no check at all.

A closed island has no cell on the edge. So every island that isn't closed has at least one cell there. Walk round the edge, and you meet all of them. Mark each of those islands whole. Any land with no mark is then part of a closed island.

So the work has two parts:

1. Look at every cell on the four edges. When one is unmarked land, mark its whole island. Don't count it.
2. Scan the whole grid. When a cell is unmarked land, add one to the count, then mark its whole island.

The picture below runs both parts on the last example, one island at a time. Watch the island on the left. Its top cell is inside the grid, but the edge finds it first, so the scan never counts it.

<figure data-figure="floods"></figure>

### Marking one island

Marking everything joined to a start cell is called a flood fill. Keep a stack, a pile of cells still to visit. Take a cell off and look above, below, left and right of it. Any unmarked land there is part of the same island: mark it, and put it on the stack. The code calls these cells `joined`. When the stack is empty, the island is done.

The picture below shows the same run again, one cell at a time. Watch the start of each island: the stack is empty, and nothing marked touches the new cell across a side.

<figure data-figure="spread"></figure>

This order, following one path to its end before going back, is a depth-first search. A queue in place of the stack works too, and gives the same marks.

### Why it is correct

The edge pass marks only islands that touch the edge, and it misses none of them. So the scan can only count closed islands. It counts each one once, because its first cell adds one and the flood marks the rest.

Two near-misses are worth running:

- **Checking only some edges.** In test `bottom-touch`, the island reaches the edge only in the bottom row. Leave that row out and the answer is 1, not 0.
- **Stepping diagonally.** In test `diagonal-touch`, a closed cell touches another closed cell at a corner, and that one touches edge land at a corner. A flood that crosses corners joins all three, and the answer drops from 2 to 0.

### Cost

For `R` rows and `C` columns, the time is O(R × C). The edge pass and the scan look at each cell a fixed number of times. Each land cell goes on the stack once and checks four neighbours.

The space is O(R × C), for the marks and the stack. A recursive flood uses the same space, but one long winding island can hold thousands of cells. That many nested calls can overflow, so the code keeps its own stack.
