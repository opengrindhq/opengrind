There are `n` currencies, numbered from 0 to `n - 1`, and a list of exchange quotes. Quote `i` says that one unit of currency `pairs[i][0]` buys `rates[i]` units of currency `pairs[i][1]`.

A quote also works backwards: one unit of `pairs[i][1]` buys `1 / rates[i]` units of `pairs[i][0]`.

You can chain quotes, paying for each one with what the last one bought. The quotes agree with each other: every chain between the same two currencies gives the same rate.

<figure data-figure="question"></figure>

Return how many units of `target` one unit of `source` buys. If `source` and `target` are the same currency, return 1. If no chain of quotes links them, return -1.

An answer within `0.000001` of the true value is accepted.

## Constraints

- `2 <= n <= 100000`
- `0 <= len(pairs) <= 200000`, and `rates` has the same length.
- Each `pairs[i]` holds two different currencies, and no two quotes link the same pair of currencies.
- `0 <= source < n` and `0 <= target < n`
- `0 < rates[i] <= 10000`
- The rate from `source` to every currency reachable from it is between `10^-100` and `10^100`, so answers fit in a double.
