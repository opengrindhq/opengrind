## Check each cell against every guard

Take each empty cell in turn. Look up, down, left and right, walking until you meet a wall, a guard, or the edge of the grid. The cell is guarded if the first thing met in some direction is a guard. This is correct, because a guard sees exactly those cells. But a single cell can take up to `m + n` steps to check, and there are up to `m × n` cells. On a grid that is two rows by 50,000 columns, with a guard at each end and a wall far from both, most cells take tens of thousands of steps. The time is O(m n (m + n)), and the space is O(guards + walls) for the sets of blocked positions.

## Walk outward from each guard

Mark the grid: 0 for an empty cell, 1 for a guard, 2 for a wall, and 3 for an empty cell that is seen. From each guard, walk in each of the four directions. Each step marks the cell as seen, and the walk stops at a wall or at another guard.

Why is this fast? Take one direction, say right. A cell is walked in that direction only by the nearest guard to its left with nothing blocking between them. There is at most one such guard, so each cell is walked at most once per direction. Four directions give at most four walks per cell. The total time is O(m n + guards + walls), and the space is O(m n).

On the first example, `m = 3`, `n = 4`, guards at `(0, 0)` and `(2, 3)`, and a wall at `(1, 1)`. The top-left guard marks the top row and the left column. The bottom-right guard marks the right column and the bottom row. The empty cells are 9, the seen cells are 8, and the one cell left is row 1, column 2. The answer is 1.
