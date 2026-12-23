In a binary search tree, every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

You get the root of such a tree and a value `val` that is not in it. Add `val` as a new leaf so the tree is still a binary search tree. Don't move or change any other node. Return the root.

There is always exactly one place where the new leaf can go. If the tree is empty, the new node becomes the root.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 0 and 10^4 nodes.
- Every node value is between -10^8 and 10^8, and no two nodes share a value.
- `-10^8 <= val <= 10^8`, and `val` is not in the tree.
