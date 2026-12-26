You get two square grids of 0s and 1s, each stored as a quad-tree, `tree1` and `tree2`. Both grids have the same side length `n`, and `n` is a power of two.

A quad-tree node is either a leaf or an inner node. A leaf holds one value, 0 or 1, and stands for the whole square under it. An inner node stands for its square split into four equal quarters, with one child for each quarter, in the order top-left, top-right, bottom-left, bottom-right.

In the input, a leaf is written as `0` or `1`. An inner node is written as the list of its four children, in that order. The inputs are valid quad-trees, but they may not be in smallest form: four leaves with the same value can sit under one inner node.

Return the quad-tree of the cell-by-cell logical OR of the two grids: a cell is 1 when it is 1 in either grid. Write the answer in the same format.

The answer must be in smallest form. Any square whose cells are all 0, or all 1, is a single leaf and is never split into four.

<figure data-figure="question"></figure>

## Constraints

- `n = 2^x` for some `0 <= x <= 9`, so `1 <= n <= 512`.
- Both trees describe grids of the same size `n`.
- Every cell is 0 or 1.
