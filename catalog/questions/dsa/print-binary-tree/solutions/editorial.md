## Place each node as the tree is walked

The grid's size depends only on the height of the tree. A single node has height 0, and each level below adds one. So the height comes first, and it sets both the number of rows, `H + 1`, and the number of columns, `2^(H+1) - 1`.

Then walk the tree from the root, passing each node its row and column. A node writes its value into its cell. Its children go one row down, one step to the left or to the right. The step is `2^(H - r - 1)`, where `r` is the node's row. The step halves as you go down, so the two subtrees of any node never reach the same cells.

Take `[4, -3, 8]`. The height is 1, so the grid has 2 rows and 3 columns. The root goes to row 0, column 1. The step from row 0 is `2^(1 - 0 - 1) = 1`. The left child, -3, goes to row 1, column 0. The right child, 8, goes to row 1, column 2. Every other cell stays an empty string.

Cost: finding the height visits each node once. The grid holds `(H + 1) × (2^(H+1) - 1)` cells. With at most 10 levels, that is at most 10 × 1023 cells, so the grid is the whole cost. The limits are small enough that this single pass is the answer, and nothing else here is worth trying.
