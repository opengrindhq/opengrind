You are given a binary search tree. For every node, all values in the left subtree are smaller and all values in the right subtree are larger. You also get an integer `target` and a count `k`.

Return the `k` values in the tree that are nearest to `target`. The distance between a value and `target` is their absolute difference. `target` itself may or may not be in the tree.

<figure data-figure="question"></figure>

You may return the values in any order. The tests are chosen so that only one set of `k` values is correct.

## Constraints
- The tree has `n` nodes, with `1 <= k <= n <= 10^4`.
- `0 <= Node.val <= 10^9`, and all values are distinct.
- `-10^9 <= target <= 10^9`
