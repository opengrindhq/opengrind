A picture is an `N x M` grid of `0` and `1` values. A `1` is land and a `0` is water. Land cells that touch horizontally or vertically make up one island.

Two islands have the same shape when one can be slid onto the other so that every cell lines up. Turning an island or flipping it makes a different shape, so it counts as a new one.

Return how many different shapes the islands make.

## Constraints

- `1 <= N, M <= 500`
- Each cell is `0` or `1`.
