You are given a tree of integers as one list, `encoding`. A node can have any number of children.

A node is **special** when the path from the root down to it holds no value twice. The path includes the root and the node itself. Return how many nodes are special.

The list describes the tree like this:

- It starts with the root's value.
- Then it takes the nodes level by level from the root, each level from left to right. For each node it gives the number of children, followed by the children's values from left to right.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- The tree has at least 1 and at most 100,000 nodes.
- Each value is an integer from -10^9 to 10^9. Values can repeat.
- `encoding` always describes one valid tree. Its length is twice the number of nodes.
