## Flood fill from each unvisited cell

Finding farmland is easy. The hard part is that a group has many cells, and it must be reported once.

One way is to remember every cell we have visited. Scan the land row by row. Skip forest, and skip farmland we have seen. Farmland not seen yet starts a new group. From it, visit all the farmland joined by sides, and mark each cell as seen. Keep the smallest and largest row and column reached: those four numbers describe the group.

This never misses or repeats a group. Groups share no side, so the cells we reach are one whole group and nothing else.

The picture below runs this on the first example. Watch the whole square turn true at its first cell. The scan then skips the other three.

<figure data-figure="flood"></figure>

Visiting joined cells this way is called a flood fill. The code keeps a stack, a pile of cells still to visit.

On `m` rows and `n` columns the time is O(m × n), since each cell is scanned once and visited at most once. The second grid holds a mark for every cell, and the stack can grow with the group. So the extra space is O(m × n) too.

## Start at each first cell, then walk to the last

The flood fill works for groups of any shape. Ours are solid rectangles, so two cells describe a whole group: its first cell, at the top left, and its last cell, at the bottom right. We don't need to visit or remember the rest.

### Find the first cell

The scan sees one cell at a time. How can it tell that a cell is the first of its group? Looking only at the cell above is not enough, as the next picture shows on one wide group.

<figure data-figure="up-only"></figure>

So look to the left as well. Farmland that finds no farmland in either place is a first cell. Watch the cells that are left without a cross.

<figure data-figure="first-cells"></figure>

Why does this never miss? Any other cell of a rectangle has a cell of its own group above it or to its left, so it is skipped. The first cell has neither. Farmland there would share a side with it, so it would belong to the group, and the group would start earlier.

Groups that meet only at a corner cause no trouble, since we never look at corners.

### Find the last cell

From the first cell, walk down while the next cell is farmland. That gives the last row. Then go back and walk right for the last column.

<figure data-figure="walk"></figure>

Each walk stops at the edge of the group, because the next cell is forest or off the grid. A single diagonal walk looks shorter, but it only works for squares.

<figure data-figure="diagonal"></figure>

### The edges of the grid

The top row has no cell above, and the first column has none to its left. Test for that before you read. In Python, `land[-1]` is the last row, so a missing test does not crash. On a grid of one farmland cell, that cell finds itself above and the answer comes back empty.

### Cost

The scan reads each cell and at most two neighbours. The two walks of a group never take more steps than the group has cells. So the time is still O(m × n). What we save is memory: with no second grid and no stack, the extra space is O(1) beyond the answer.
