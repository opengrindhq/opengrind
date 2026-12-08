You get a binary tree. Every node has either zero children or two children. When a node has two children, its value is the smaller of the two children's values. So the root always holds the smallest value in the tree.

Return the second smallest distinct value in the tree. Values that repeat do not count as a second value. If the tree has no second distinct value, return -1.

## Constraints

- The number of nodes is in the range [1, 25].
- Every node has zero or two children.
- 1 <= Node.val <= 2^31 - 1
- root.val == min(root.left.val, root.right.val) for each node that has children.
