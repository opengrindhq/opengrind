You are given a binary search tree, where every node's left subtree holds smaller values and its right subtree holds larger ones. You also get a number `target` and a count `k`.

Return the `k` node values that are nearest to `target`, where nearness means the absolute difference between a value and `target`. Return them in any order.

All node values are distinct. There is only one correct set of `k` values: no two candidates sit at the same distance from `target` at the cut-off.

## Constraints
- The number of nodes is `n`, with `1 <= k <= n <= 10^4`.
- `0 <= Node.val <= 10^9`
- `-10^9 <= target <= 10^9`
- All node values are distinct.
