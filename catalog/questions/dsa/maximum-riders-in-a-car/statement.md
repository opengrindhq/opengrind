There are `N` riders. Rider `i` has a range from `low[i]` to `high[i]`, both ends included. The two lists have the same length `N`.

Choose a number `k`, then choose exactly `k` riders. Every chosen rider's range must contain the value `k - 1`. Return the largest `k` for which this can be done. If no `k` of at least 1 works, return 0.

## Constraints

- `1 <= N <= 10^5`
- `0 <= low[i] <= high[i] <= 10^5`
