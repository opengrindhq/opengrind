You are given a square grid `grid` with `n` rows and `n` columns, where every cell holds 0 or 1. Build a quad tree that describes the grid, and return its root.

Build the tree block by block, starting with the whole grid. If every cell of the current block holds the same value, make a leaf with that value and stop. Otherwise, cut the block into four equal smaller squares (top-left, top-right, bottom-left and bottom-right), make a node for each of them, and build each one the same way.

Each node has two fields: `val`, and `isLeaf`, which is true when the node has no children. A leaf keeps its value in `val`. A node that is not a leaf has four children. Its `val` is not part of the output, so any value is fine there.

Output format: a leaf is written as its value, 0 or 1. A node with children is written as the list of its four children, in the order top-left, top-right, bottom-left, bottom-right.

## Constraints

- The grid is square: `n` rows, each with `n` cells.
- `n` is 2^x for a whole number x from 0 to 6, so `n` is 1, 2, 4, 8, 16, 32 or 64.
- Each cell holds 0 or 1.
