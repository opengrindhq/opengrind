You get a binary tree as a list called `values`, written in level order. Return `true` if every leaf node sits at the same depth, and `false` otherwise. A leaf is a node with no children. The root has depth 0, and each child is one level deeper than its parent.

A real node is any entry that is not `-1`. Entry `0` is the root. Number the real nodes from `0` in list order, so the root is node `0`. Node `k` has its left child at entry `2k + 1` and its right child at entry `2k + 2`. The value `-1` means there is no child in that place, so every real node always takes two entries.

## Constraints

- `1 <= len(values) <= 199,999`
- `values[0]` is the root, never `-1`
- Every real node has a value from `0` to `10^4`
- The length is always `1 + 2 * (number of real nodes)`
