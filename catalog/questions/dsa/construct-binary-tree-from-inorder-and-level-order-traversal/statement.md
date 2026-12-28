You are given two lists that hold the values of the same binary tree. Rebuild the tree and return its root.

- `inorder` lists a node's whole left subtree, then the node, then its whole right subtree. Each subtree is listed the same way.
- `level_order` lists the values one level at a time, from the top down, and each level from left to right.

The picture shows both lists for the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= inorder.length <= 500`
- `level_order` has the same length and holds the same values as `inorder`
- All values are distinct
- Values are integers from `-10^4` to `10^4`
- Both lists come from one valid binary tree
