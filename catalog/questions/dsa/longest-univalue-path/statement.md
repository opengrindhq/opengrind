A binary tree is given by its root. Find the longest path in which every node holds the same value.

The path may go up toward the root and back down, or stay inside one branch. It may pass through the root or not. Its length is the number of edges on it, so a single node has length 0.

An empty tree has no nodes and no path, so its answer is 0.

Return the length of the longest path whose nodes all hold the same value.

## Constraints

- The number of nodes is in the range [0, 10^4].
- Each node holds an integer from -1000 to 1000.
- The depth of the tree is at most 1000.
