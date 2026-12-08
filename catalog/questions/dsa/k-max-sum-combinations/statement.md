You are given two arrays of integers `a` and `b`, each of length `N`, and an integer `k`.

A combination picks one element from `a` and one from `b`. Each choice of positions is its own combination, so two different combinations can have the same sum, and each one counts.

Return the `k` largest sums over all combinations, in descending order.

## Constraints

- `1 <= N <= 10^5`, the length of both arrays
- `1 <= k <= N`
- `-10^9 <= a[i] <= 10^9` and `-10^9 <= b[i] <= 10^9`
