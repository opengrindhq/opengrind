A family starts with one member, the root, in generation 1. Every member has a flag: `true` means male and `false` means female. The root's flag is `true`.

Every member has exactly two children in the next generation, in this order:

- A member with flag `true` has a `true` child first, then a `false` child.
- A member with flag `false` has a `false` child first, then a `true` child.

Generation `n` has 2^(n - 1) members, in positions 1 to 2^(n - 1) from left to right. The children of an earlier parent come before the children of a later parent.

Given two integers `n` and `k`, return the flag of the member at position `k` of generation `n`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 50`
- `1 <= k <= 2^(n - 1)`
