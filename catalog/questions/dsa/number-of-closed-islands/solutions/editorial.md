## Mark edge land first, then count what is left

Land that touches the outer edge can never be closed. So start by marking all of it. Walk the first and last columns and the first and last rows. Each land cell you find there starts a flood that marks every land cell it can reach, moving up, down, left or right.

Once that is done, every land cell still unmarked belongs to an island that does not touch the edge, so every one of those islands is closed. Walk the grid once more. Each time you find an unmarked land cell, flood its island and add one to the count. The flood marks the whole island, so no island is counted twice.

Take the first example, `grid = [[1, 1, 1, 1], [1, 0, 0, 1], [1, 1, 0, 1], [1, 1, 1, 1]]`. None of its land is on the edge, so the first two passes mark nothing. The scan meets the land at row 1, column 1 and floods the three land cells there. That is one flood, so the answer is 1.

Each cell is visited a constant number of times across the passes. That is O(R × C) time for an R-by-C grid, and the same amount of space for the marks. At 100 by 100 that is about ten thousand cells, which is quick.

Flooding only up, down, left and right is part of the rule. Two land cells that touch only at a corner are different islands, so diagonal steps must not join them.
