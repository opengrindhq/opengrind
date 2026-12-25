You are given the root of a binary tree and a number `k`. Each node holds a positive integer.

The root is level 1, its children are level 2, and so on. The total of a level is the sum of the values on it.

Return the `k`-th largest level total. Each level counts separately, so two levels with the same total take two places. If the tree has fewer than `k` levels, return `-1`.

<figure data-figure="question"></figure>

In the examples the tree is written as a list, from the top level down, each level left to right. `null` marks a missing child. A missing node has no entries of its own, and `null` entries at the end are left out.

## Constraints

- The tree has `n` nodes, with `2 <= n <= 10^5`.
- `1 <= Node.val <= 10^6`
- `1 <= k <= n`
- A level total can be larger than `2^31 - 1`, so it needs a 64-bit integer.
