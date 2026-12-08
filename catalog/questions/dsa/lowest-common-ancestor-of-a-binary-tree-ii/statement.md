You get a binary tree whose node values are all distinct, and two integers `p` and `q` with `p` not equal to `q`.

Find the deepest node that has both `p` and `q` in its subtree, where a node's subtree includes the node itself. Return its value as a list with one entry.

If `p` or `q` is not a value in the tree, return an empty list.

## Constraints
- The number of nodes is in the range `[1, 10^4]`.
- `-10^9 <= Node.val <= 10^9`
- All node values are distinct.
- `-10^9 <= p, q <= 10^9` and `p != q`
