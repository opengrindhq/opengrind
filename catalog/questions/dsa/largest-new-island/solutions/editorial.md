## Walk from every usable cell

A water cell may join the new island only if none of its eight surrounding cells is land. That depends on the existing land alone, not on which other cells the island takes. So the new island can be any side-joined group of usable cells, and the answer is the size of the largest such group.

The simple way to find it: from every usable cell, start a fresh walk over usable cells joined up, down, left or right, and count what it reaches. It is correct, but a group of `k` cells is walked `k` times. On an open `300` by `300` sea that is about `90,000` walks of `90,000` cells each, so it is too slow for the largest inputs: `O((rows times cols)^2)` time, `O(rows times cols)` space.

## Mark unusable cells, then walk each group once

Do the work in two passes.

1. Start with every water cell usable. For each land cell, mark it and its eight neighbours that are inside the grid as not usable. Use a separate grid of marks: writing them back into the input as land would make each mark block its own neighbours.
2. Scan the cells. At each usable cell not yet taken, walk its whole group with a stack, taking each cell as you push it, and count the cells. Keep the largest count.

Each land cell marks at most nine cells, and each usable cell is pushed and popped once, in exactly one walk. That is `O(rows times cols)` time and `O(rows times cols)` space. The explicit stack matters: a group can be tens of thousands of cells long, and recursion that deep runs out of stack.

## Walkthrough

Example 1 has 4 rows and 5 columns, all water except the land at row 3, column 4.

| Step | What happens |
|---|---|
| Mark | The land marks itself and its neighbours inside the grid: row 2 columns 3 and 4, and row 3 column 3. Row 2 column 3 touches it only at a corner. |
| Count | 20 cells minus those 4 leaves 16 usable cells. |
| Walk | The scan starts at row 0, column 0. Every usable cell is reachable from it by side steps, so this one walk counts 16. |
| Rest of scan | Every other usable cell is already taken. |

The answer is `16`.
