Given the `root` of a binary tree, compute the maximum sum of keys in any subtree that is a valid Binary Search Tree (BST). A subtree is a node together with all of its descendants.

Recall that a subtree of a binary tree is a valid BST if:
- All keys in its left subtree are strictly less than the subtree root's key.
- All keys in its right subtree are strictly greater than the subtree root's key.
- Both its left and right subtrees are valid Binary Search Trees.

An empty subtree is considered a valid BST with a sum of 0, so the answer is never negative.

## Constraints

- The number of nodes in the tree is in the range `[1, 4 * 10^4]`.
- `-4 * 10^4 <= Node.val <= 4 * 10^4`
