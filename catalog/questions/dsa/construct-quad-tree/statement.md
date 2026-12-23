You are given a square grid `grid` with `n` rows and `n` columns, where every cell holds 0 or 1. Build a quad tree that describes the grid, and return its root.

Start with the whole grid as one block:

- If every cell of the block holds the same value, the block is a leaf with that value.
- Otherwise, cut the block into four equal squares: top-left, top-right, bottom-left and bottom-right. The block is a node with four children, one for each square, built the same way.

<figure data-figure="question"></figure>

Each node has a value `val` and a flag `isLeaf`, which is true when it has no children. A leaf keeps its block's value in `val`. A node with children may have any `val`, because it is not part of the output.

In the output, a leaf is written as its value, 0 or 1. A node with children is written as the list of its four children, in the order top-left, top-right, bottom-left, bottom-right.

## Constraints

- The grid is square: `n` rows, each with `n` cells.
- `n` is 1, 2, 4, 8, 16, 32 or 64.
- Each cell holds 0 or 1.
