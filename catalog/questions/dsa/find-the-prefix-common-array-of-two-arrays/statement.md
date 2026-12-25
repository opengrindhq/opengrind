You are given two lists, `a` and `b`, of the same length n. Each holds every whole number from 1 to n exactly once, in some order.

For each position `i`, look at the first `i + 1` numbers of `a` and the first `i + 1` numbers of `b`. Let `c[i]` be how many numbers are in both of those parts.

Return the list `c`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a.length == b.length <= 50`
- `1 <= a[i], b[i] <= a.length`
- Each list holds every number from 1 to `a.length` exactly once.
