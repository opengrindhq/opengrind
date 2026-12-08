## Flood each island once and check every cell

An island of the second grid is a sub-island when every one of its cells is land in the first grid. So the question for each island is a single yes or no: does any cell sit on water in the first grid?

Scan the second grid row by row. When a land cell that hasn't been seen is found, it starts a new island. Walk the whole island from that cell, moving up, down, left and right through land cells of the second grid. Mark each cell as seen as it is reached, so no island is walked twice. During the walk, check each cell against the first grid. If any cell is water there, the island is not a sub-island. If the walk finishes with no water found, count it.

The walk uses an explicit stack rather than recursion. A long island can have tens of thousands of cells, and recursion on that many cells can run out of call stack.

On the first example, `grid1 = [[1,1,0],[0,1,0],[1,1,0]]` and `grid2 = [[1,0,0],[0,1,0],[0,1,1]]`:

| Start cell | Island cells | Water in grid1? | Counted? |
|---|---|---|---|
| (0, 0) | (0, 0) | no | yes, count 1 |
| (1, 1) | (1, 1), (2, 1), (2, 2) | yes, at (2, 2) | no |

The answer is 1.

Each cell of the grids is looked at a constant number of times, so the time is O(m × n), and the seen marks and the stack take O(m × n) space.
