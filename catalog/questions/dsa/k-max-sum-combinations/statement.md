You are given two arrays of integers `a` and `b`, each of length `N`, and an integer `k`.

A combination is one element of `a` added to one element of `b`. An element can be used in more than one combination.

Return the `k` largest sums over all combinations, largest first. Two combinations that use different positions are different, even when their sums are equal, so the answer can hold the same sum more than once.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 10^5`, the length of both arrays
- `1 <= k <= N`
- `-10^9 <= a[i] <= 10^9` and `-10^9 <= b[i] <= 10^9`
