There are `n` currencies, numbered from 0 to `n - 1`. You are given quoted exchange rates as pairs. Quote `i` links the currencies `pairs[i][0]` and `pairs[i][1]`, and says that one unit of `pairs[i][0]` buys `rates[i]` units of `pairs[i][1]`.

A quote can also be used backwards. One unit of `pairs[i][1]` then buys `1 / rates[i]` units of `pairs[i][0]`.

The quotes are consistent: converting through any chain of quotes between two currencies gives the same rate, so any chain will do.

Return how many units of `target` one unit of `source` buys, by chaining quotes. If `source` and `target` are the same currency, return 1. If no chain of quotes links them, return -1.

## Constraints

- `2 <= n <= 100000`
- `0 <= len(pairs) <= 200000`
- Each `pairs[i]` holds two different currencies, and no two quotes link the same pair of currencies.
- `0 <= source < n` and `0 <= target < n`
- `0 < rates[i] <= 10000`
- The rate from `source` to every currency reachable from it is between `10^-100` and `10^100`, so answers fit in a double.
