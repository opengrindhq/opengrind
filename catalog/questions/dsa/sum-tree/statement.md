You are given the root of a binary tree that holds integers. Change every node's value to the sum of its immediate children's values, using the values the children had before any change. A node with no children becomes 0.

Then return the values of the changed tree in preorder: a node, then its whole left subtree, then its whole right subtree.

## Constraints

- The tree has between 1 and `10^4` nodes.
- Each node's value is between `-10^4` and `10^4`.
