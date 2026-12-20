A binary search tree stores one value in each node. Every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

Given the root and two nodes p and q, return their lowest common ancestor, which is the deepest node that has both of them among its descendants. A node counts as its own descendant, so if one of p and q sits above the other, the upper one is the answer.

<figure data-figure="question"></figure>

## Constraints

- The tree has at least 2 and at most 10^5 nodes.
- Each value lies between -10^9 and 10^9, and no two nodes share a value.
- p and q are two different nodes, and both are in the tree.
