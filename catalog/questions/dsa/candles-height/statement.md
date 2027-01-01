You have `n` candles in a line, numbered 1 to `n`. All of them start at height 0.

You are also given a list `queries`. Each query is a pair `[L, R]`. Applying it raises every candle from `L` to `R`, both included, by 1. The same pair may appear more than once.

Remove exactly one query and apply all the others. Choose it so that as many candles as possible end at height exactly `k`.

<figure data-figure="question"></figure>

Return that largest number of candles. If no removal leaves a candle at height `k`, return 0.

## Constraints

- `1 <= n <= 10^5`
- `2 <= queries.length <= 10^5`
- `0 <= k <= 10^5`
- `1 <= L <= R <= n` for every query
