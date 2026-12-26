In an N-ary tree, a node can have any number of children. Given the root of one, return its **diameter**: the number of edges on the longest path between any two nodes.

A path moves along edges, up or down, and visits no node twice. It may pass through the root, but it doesn't have to. A tree with one node has diameter 0.

<figure data-figure="question"></figure>

Each node holds an integer. The values can repeat, and they don't affect the answer.

## Constraints

- The tree has between 1 and 10,000 nodes.
- The longest path from the root down to a leaf holds at most 1,000 nodes.
- Each node value is an integer from -10,000 to 10,000.
