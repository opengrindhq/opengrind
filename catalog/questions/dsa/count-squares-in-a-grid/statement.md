You are given several grids. Each one is `[N, M]`: a grid of `N` rows and `M` columns of unit cells.

For each grid, count the squares that can be drawn with their sides along the cell edges. Squares of every size count, from a single cell up to the largest that fits. Two squares of the same size in different places are different squares.

<figure data-figure="question"></figure>

Return one count for each grid, in the same order, each taken modulo `1000000007`.

## Constraints

- `1 <= sizes.length <= 10^5`
- Each `sizes[i]` is `[N, M]` with `1 <= N <= 10^9` and `1 <= M <= 10^9`
