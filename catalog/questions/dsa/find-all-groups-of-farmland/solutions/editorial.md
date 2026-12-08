## Flood fill from each unvisited cell

Walk the grid in row order. When you reach a farmland cell that no earlier group has claimed, start a flood fill: use a stack to visit every farmland cell connected to it by a side. Track the smallest and largest row and column you reach. Those four numbers are the group's corners.

This gives the right answer for any shape, not only rectangles. It needs a visited grid of the same size as the input and a stack that can hold many cells, so the space is O(m × n). The time is also O(m × n), since each cell is visited once.

## Find the top-left corner, then walk to the bottom-right

Every group is a solid rectangle, and no two groups share a side. So a farmland cell with no farmland above it and none to its left must be the top-left cell of its group. Every other cell of that group has a group cell above it or to its left, so the scan skips it.

From the top-left cell, walk down its column while the cells are farmland. That gives the bottom row. Then walk right along the top row while the cells are farmland. That gives the right column. Each cell is read by its own group's walks only, so the time is O(m × n) and the space is O(1) beyond the answer.

Take this grid:

```
1 1 0 0
1 1 0 1
0 0 0 1
```

Scan row 0. Cell (0,0) has nothing above or to the left, so it is a top-left corner. Walk down to row 1 and right to column 1: the group is `[0, 0, 1, 1]`. Cell (0,1) has farmland to its left, so it is skipped, and the same holds for (1,0) and (1,1). Cell (1,3) has nothing above it that is farmland and nothing to its left, so it is the next corner. Walk down to row 2 and right: the group is `[1, 3, 2, 3]`. The answer is those two groups, in any order.
