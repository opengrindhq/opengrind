You are given a `grid` of cells. Each cell holds `0` for an empty cell, `1` for a block, or `2` for a guard.

A guard looks up, down, left and right. In each direction it sees every empty cell up to the first block, the first guard or the edge of the grid. It sees nothing past that point.

A cell is **safe** when it is empty and no guard sees it. Blocks and guards are never safe.

A walker enters the grid at any corner that is safe. From there it steps up, down, left or right, and only onto safe cells.

<figure data-figure="question"></figure>

Return `true` if the walker can stand on the cell at row `target_row`, column `target_col`, and `false` otherwise. Rows and columns are numbered from 0. If the target isn't safe, or no corner is, the answer is `false`.

## Constraints

- `1 <= rows, cols <= 300`
- Every cell is `0`, `1` or `2`.
- `0 <= target_row < rows` and `0 <= target_col < cols`
