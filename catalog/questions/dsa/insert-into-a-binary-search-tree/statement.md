You get the root of a binary search tree and a value `val` that is not in the tree yet. Add `val` to the tree and return the root.

In a search tree, every value in a node's left subtree is smaller than the node, and every value in its right subtree is larger. The insertion must keep that true.

Place the new value by this rule, so the answer is always the same. Start at the root. If `val` is smaller than the value of the node you are on, move to its left child. If it is larger, move to its right child. Keep moving until the child you need is empty, and put a new leaf holding `val` there. If the tree is empty, `val` becomes the root.

Return the root.

## Constraints

- The tree has between 0 and 10^4 nodes.
- Every node value is between -10^8 and 10^8, and no two nodes share a value.
- `-10^8 <= val <= 10^8`, and `val` is not already in the tree.
