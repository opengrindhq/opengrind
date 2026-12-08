Each node of a binary tree holds a whole number. The root is at depth 1, and all nodes at the same depth form one level. The total of a level is the sum of the values on that level.

Given the root of the tree and a positive whole number `k`, return the `k`-th largest level total. Totals that are equal count as separate entries, so two levels that both total 7 take two places in the ranking, one after the other.

If the tree has fewer than `k` levels, return `-1`.

## Constraints

- the tree has `n` nodes, with `2 <= n <= 10^5`
- `1 <= Node.val <= 10^6`
- `1 <= k <= n`
- a level total can be larger than 2^31, so use a wide integer for totals
