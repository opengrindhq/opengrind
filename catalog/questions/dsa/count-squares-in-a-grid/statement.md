You are given several test cases. Each one is a grid of `N` rows and `M` columns of unit cells. For each grid, count every square that can be drawn with its sides along the cell edges. Squares of every size count, from one cell up to the largest that fits.

Return one answer per test case, in the same order, each taken modulo `1000000007`.

## Constraints

- `1 <= sizes.length <= 10^5`
- Each `sizes[i]` is `[N, M]` with `1 <= N <= 10^9` and `1 <= M <= 10^9`
