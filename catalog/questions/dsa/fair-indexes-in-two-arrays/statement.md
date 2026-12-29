Two lists of integers, `a` and `b`, each have `n` numbers.

A split at index `k` cuts both lists right after index `k`. The left part is index 0 through `k`, and the right part is index `k + 1` through the end.

<figure data-figure="question"></figure>

The split is fair when all four parts have the same sum: the left and right parts of `a`, and the left and right parts of `b`.

No part may be empty, so `k` runs from 0 to `n - 2`.

Return the number of fair splits.

## Constraints

- `2 <= n <= 10^5`
- `-10^4 <= a[i], b[i] <= 10^4`
