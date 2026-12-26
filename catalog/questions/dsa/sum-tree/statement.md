You are given the root of a binary tree of integers. Change every node's value to the sum of its children's values. Use the values the children held before any change.

Only the node's own two children count, not nodes further down. A missing child adds `0`, so a node with no children becomes `0`.

Then return the values of the changed tree as a list in preorder: a node, then its whole left subtree, then its whole right subtree.

The tree is given as a level-order list, with `null` for a missing child. Values can repeat and can be negative. The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `1` and `10^4` nodes.
- Each node's value is between `-10^4` and `10^4`.
