You are given the root of a binary tree. Each node holds an integer, and has up to two children: a left one and a right one. Either can be missing. Values can repeat.

Return the values of all the nodes in postorder. For every node, that means:

1. first, everything in its left subtree;
2. then, everything in its right subtree;
3. last, the node itself.

The same order holds inside each subtree. An empty tree gives an empty list.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes is in the range `[0, 100]`.
- Each value is in the range `[-100, 100]`.
