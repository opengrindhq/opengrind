## Count by the set of unfixed positions

Split the permutations by which positions do not hold their own index. If `m` positions are unfixed, the other `n - m` positions are fixed. There are `C(n, m)` ways to pick the `m` unfixed positions. The values in those positions must be arranged so that none of them lands on its own index. Call that count `D(m)`: it is 1 for `m` = 0, 0 for `m` = 1, 1 for `m` = 2, 2 for `m` = 3 and 9 for `m` = 4. Each permutation is counted exactly once, under its own set of unfixed positions. So the answer is the sum of `C(n, m)` times `D(m)` for every `m` from 0 to `n - k`.

## Factorial table

Build every factorial from 0 up to `n`, and read each `C(n, m)` from the table. This is correct for small `n`, but it needs `n + 1` entries, so the time and space are O(n). With `n` as large as `10^15` it cannot finish.

## Falling factorial sum

Since `k` is at least `n - 4`, `m` never goes above 4. So there are at most five terms. `C(n, m)` is the product of `m` falling terms, from `n` down to `n - m + 1`, divided by `m!`. Reduce each factor mod 1000000007, multiply by the modular inverse of `m!`, and weight by the table of `D` values. Each term is constant work, so the whole thing is O(1) time and O(1) space.

## Walkthrough

Take `n = 5` and `k = 3`. Then `n - k` is 2, so `m` runs over 0, 1 and 2.

| m | C(5, m) | D(m) | term |
|---|---|---|---|
| `0` | `1` | `1` | `1` |
| `1` | `5` | `0` | `0` |
| `2` | `10` | `1` | `10` |

The total is `11`. For `m` = 2, the two unfixed positions must swap, which is the one valid arrangement, and the other three positions hold their own index.
