You are given a binary tree as a list of integers, `values`, in level order. Return `true` if every leaf is at the same depth, and `false` if not. A leaf is a node with no children. The root is at depth 0, and each child is one level deeper than its parent.

The list describes the tree like this:

- Entry `0` is the root. Any entry that is not `-1` is a real node.
- Number the real nodes `0, 1, 2, ...` in list order, so the root is node `0`.
- Node `k` has its left child at entry `2k + 1` and its right child at entry `2k + 2`. A `-1` there means that child is missing.

Every real node has these two entries, even a leaf. A `-1` has none. Values can repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of real nodes <= 99,999`
- `values.length == 1 + 2 * (number of real nodes)`
- `values[0]` is never `-1`.
- Every real node has a value from `0` to `10,000`.
