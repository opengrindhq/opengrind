A grid has `m` rows and `n` columns, and every cell holds `0` or `1`. A route starts at the top-left cell and ends at the bottom-right cell. Each step moves one cell right or one cell down, and every cell on the route must hold `1`.

You may flip at most one cell, changing a `0` to a `1` or a `1` to a `0`. You may not flip the top-left cell or the bottom-right cell. Both of those hold `1` in the input.

Return `true` if, after at most one flip, no route exists from the top-left cell to the bottom-right cell. Otherwise return `false`. If no route exists before any flip, return `true`.

## Constraints

- `1 <= m, n <= 1000`
- `1 <= m * n <= 10^5`
- Every cell holds `0` or `1`.
- The top-left and bottom-right cells both hold `1`.
