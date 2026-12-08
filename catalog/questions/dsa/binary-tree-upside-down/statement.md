You are handed the top node of a binary tree. Reshape the tree so that it hangs the other way up, and return the node that is now at the top.

The turn works down the left side of the tree. The old left child becomes the new root. The old root becomes the right child of that new root, and the old right child becomes its left child. Do the same steps for every node that was on the left side, so that the whole left side is turned.

Every right node in the tree has a left sibling and no children. The tree may have no nodes at all.

## Constraints

- The number of nodes is at most 10.
- `0 <= Node.val <= 10`
- Every right node has a left sibling that shares its parent.
- Every right node has no children.
