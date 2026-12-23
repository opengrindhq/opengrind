You are given the root of a binary tree, as a level-order list with `null` for a missing child.

A path moves from node to node along the edges that join a parent and its child. It visits no node twice. It can start and end at any node, and it does not have to pass through the root. Its length is the number of edges it uses.

Return the tree's diameter: the length of its longest path. A tree with one node has diameter 0.

The picture below shows the second example. Its longest path is 10, 30, 50, 70, 90, which uses 4 edges.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10^4 nodes.
- Each node's value is between -100 and 100. Values can repeat, and they don't affect the answer.
