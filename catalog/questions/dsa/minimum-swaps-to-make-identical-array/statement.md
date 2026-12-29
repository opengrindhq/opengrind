You are given two arrays, `a` and `b`, of the same length `n`. No value appears twice in `a`. `b` holds the same values, possibly in a different order.

In one move, you may swap any two elements of `b`. They don't have to be next to each other. `a` never changes.

Return the fewest moves that make `b` identical to `a`. If they already match, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `0 <= a[i], b[i] <= 10^9`
- `b` is a rearrangement of `a`
