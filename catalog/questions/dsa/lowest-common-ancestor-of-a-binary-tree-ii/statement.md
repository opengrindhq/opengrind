You are given the root of a binary tree and two different integers, `p` and `q`. Every node holds a different value. The values are in no particular order.

Find the deepest node that has both `p` and `q` in its subtree. A node's subtree is the node itself and everything below it, so if one of the two is above the other, the upper one is the answer.

<figure data-figure="question"></figure>

Return that node's value as a list with one item. If `p` or `q` is not in the tree, return an empty list.

## Constraints

- The tree has between 1 and 10^4 nodes.
- Each value is an integer between -10^9 and 10^9.
- `p` and `q` are integers between -10^9 and 10^9, and `p != q`.
