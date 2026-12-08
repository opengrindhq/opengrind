You are given the root of a binary tree. Write the tree as one string, following these rules:

- Each node is written as its integer value.
- A node's children are written in parentheses right after it. The left child comes first, then the right child.
- Each child's whole subtree is written inside its own pair of parentheses.
- A pair of empty parentheses `()` is left out, unless the node has a right child and no left child. Then `()` is written for the missing left child, so the right child cannot be mistaken for a left child.

Nodes are written in preorder: a node comes before its children. Return the string.

## Constraints

- `1 <= number of nodes <= 10^4`
- `-1000 <= node value <= 1000`
