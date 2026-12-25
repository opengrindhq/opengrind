You are given the root of a binary tree. Turn the tree upside down along its left side, and return the new root.

Turning a node means three moves:

1. Its old left child takes its place at the top.
2. Its old right child, if it has one, becomes the left child of that new top.
3. The node itself becomes the right child of that new top.

Do this for every node on the left side that has a left child. The last node on the left side ends up as the root of the whole tree.

<figure data-figure="question"></figure>

Every right child has a left sibling and no children. Values may repeat. If the tree is empty, return an empty tree.

## Constraints

- The tree has 0 to 10 nodes.
- `0 <= Node.val <= 10`
