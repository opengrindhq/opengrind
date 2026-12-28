You are given the `root` of a binary tree of integers. The subtree of a node is that node together with every node below it.

For each node, find the sum of all the values in its subtree. Return the sums as a list in level order: from the top level to the bottom, and from left to right within a level.

The list has exactly one sum for each node. Missing children add no entry.

<figure data-figure="question"></figure>

## Constraints
- The tree has between 1 and 100,000 nodes, and it can be a single long chain.
- Each node's value is an integer from -10,000 to 10,000. Values can repeat.
- Each subtree sum fits in a 32-bit signed integer.
