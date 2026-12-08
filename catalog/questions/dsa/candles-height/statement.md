You have `N` candles, numbered 1 to `N`, and all of them start at height 0.

You are given `Q` queries. Query `j` is a pair `[L, R]`. Applying it raises the height of every candle from `L` to `R`, both included, by 1.

Remove exactly one of the `Q` queries and apply all the others. Then count the candles whose height is exactly `K`. Pick the query to remove so that this count is as large as possible.

Return that largest count.

## Constraints

- `1 <= N <= 10^5`
- `2 <= Q <= 10^5`
- `0 <= K <= 10^5`
- `1 <= L <= R <= N` for every query
