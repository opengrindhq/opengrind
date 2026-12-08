A binary tree can be drawn as a grid of text cells. The grid has one row for each level of the tree. Each cell holds a node's value as text in plain decimal form (`-3`, `0`, `42`), or an empty string when no node sits there.

Given the root of a binary tree, build that grid. Let `H` be the number of edges on the longest path from the root down to a leaf, so a single node has `H = 0`. The grid has `H + 1` rows and `2^(H+1) - 1` columns. Rows and columns are numbered from 0.

- Put the root in row 0, in column `2^H - 1`, which is the middle column.
- A node in row `r` and column `c` has its left child in row `r + 1` and column `c - 2^(H - r - 1)`. Its right child goes in row `r + 1` and column `c + 2^(H - r - 1)`.
- Keep placing nodes this way until every node in the tree has a cell.
- Every cell that no node fills holds an empty string.

Return the grid as a list of rows, where each row is a list of strings.

## Constraints

- The tree has between 1 and 1024 nodes.
- Every node value is an integer from -99 to 99.
- The longest path from the root to a leaf has at most 10 nodes.
