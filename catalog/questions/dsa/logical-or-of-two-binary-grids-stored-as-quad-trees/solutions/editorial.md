## Expand both grids and rebuild

Paint each tree into one square grid of cells, with the cells that are 1 in either tree marked 1. Then rebuild the smallest quad-tree: a square whose cells are all the same is one leaf, and any other square splits into four quarters and recurses. This is simple and correct. But the grid can have 512 × 512 cells, and each rebuilding level checks every cell again. That is O(n² log n) for side length n.

## Combine the quarters

Work on the two trees together, one pair of matching squares at a time.

- If either square is a leaf of 1, the OR of that square is all 1s. The answer is that leaf, and the other tree doesn't matter.
- If one square is a leaf of 0, the other square is the answer. Treat the 0 leaf as four 0 leaves, so the other side is still combined quarter by quarter. That way the answer is in smallest form.
- If both are split, OR each pair of matching quarters, then look at the four results. If all four are leaves with the same value, return one leaf. Otherwise return a node with the four results as its quarters.

Take example 2, with `tree1 = [0, 1, 1, 0]` and `tree2 = [1, 0, 0, 0]`. Neither root is a leaf of 1, so pair up the quarters. The top-left pair is a 0 leaf and a 1 leaf, so that quarter is 1. The other three pairs are 1 with 0, 1 with 0 and 0 with 0, giving 1, 1 and 0. The four results are 1, 1, 1 and 0, not all the same, so the root stays split: `[1, 1, 1, 0]`.

Each node of either tree is visited once, so the time is O(N), where N is the number of nodes in both trees. The extra space is the recursion depth, at most about ten levels.
