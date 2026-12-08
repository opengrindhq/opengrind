## Track minimum bounds

Every operation `[a, b]` increments the subgrid of cells `(r, c)` where `0 <= r < a` and `0 <= c < b`. Since every operation includes cell `(0, 0)`, that cell receives every increment. Its final value equals the total number of operations, which is the maximum possible value anywhere in the grid.

A cell `(r, c)` receives every increment if and only if it falls inside every operation's rectangle:
`r < min_((a, b) in ops) a and c < min_((a, b) in ops) b`

If `ops` is empty, no cells are incremented. Every cell remains `0`, so all `m * n` cells share the maximum value.

Otherwise, the cells with the maximum value form a rectangle from row `0` to `min(a) - 1` and column `0` to `min(b) - 1`. The number of such cells is `min(a) * min(b)`. Because `a <= m` and `b <= n`, initializing the minimum bounds to `m` and `n` correctly handles both empty and non-empty inputs.

On the first example, `m = 4`, `n = 5`, and `ops = [[2, 3], [3, 2]]`:

| Operation | Row bound `a` | Col bound `b` | Running `min(a)` | Running `min(b)` |
|---|---|---|---|---|
| Initial | - | - | 4 | 5 |
| `[2, 3]` | 2 | 3 | 2 | 3 |
| `[3, 2]` | 3 | 2 | 2 | 2 |

The overlapping area is `2 * 2 = 4`.

This single pass visits each operation once: `O(len(ops))` time and `O(1)` space.
