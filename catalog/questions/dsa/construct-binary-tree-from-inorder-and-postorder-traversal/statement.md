You get two lists of the values of one binary tree. No two values are the same.

- `inorder` lists a node's whole left side, then the node, then its whole right side, starting at the root.
- `postorder` lists a node's whole left side, then its whole right side, then the node, starting at the root.

Rebuild the tree and return its root.

<figure data-figure="question"></figure>

## Constraints

- `1 <= inorder.length <= 3000`
- `postorder.length == inorder.length`
- `-3000 <= inorder[i], postorder[i] <= 3000`
- Every value is different, and both lists hold the same values.
- Both lists come from one real binary tree, so exactly one tree fits them.
