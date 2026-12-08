A grid has `rows` rows and `cols` columns. Each cell holds `0` for an empty cell, `1` for a block, or `2` for a guard.

A guard sees in four directions: up, down, left and right. Its sight runs through empty cells and stops just before the first cell that is not empty. That cell may be a block or another guard. Sight also stops at the edge of the grid. Every empty cell a guard sees is unsafe.

A cell is safe when it is empty and no guard sees it. Guard cells and blocks are never safe.

A walker may enter the grid at any of the four corners, but only through a corner that is safe. From any cell, the walker can step to a side-adjacent safe cell.

Given a target cell, return `true` if the walker can stand on it, and `false` otherwise. A target that is not safe gives `false`. If no corner is safe, the answer is `false`.

## Constraints

- `1 <= rows, cols <= 300`
- Every cell is `0`, `1` or `2`.
- `0 <= target_row < rows` and `0 <= target_col < cols`
