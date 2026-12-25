Draw a binary tree as a grid of text cells, with one row for each level of the tree.

Let `H` be the number of edges on the longest path from the root down to a leaf. A single node has `H = 0`. The grid has `H + 1` rows and `2^(H+1) - 1` columns, both numbered from 0.

- The root goes in row 0, in the middle column, `2^H - 1`.
- For a node in row `r` and column `c`, the left child goes in row `r + 1`, column `c - 2^(H - r - 1)`. The right child goes in row `r + 1`, column `c + 2^(H - r - 1)`.
- A node's cell holds its value as text, such as `"-3"`, `"0"` or `"42"`. Every other cell holds an empty string.

<figure data-figure="question"></figure>

Given the root of the tree, return the grid as a list of rows, where each row is a list of strings.

## Constraints

- The tree has between 1 and 1023 nodes.
- The longest path from the root to a leaf has at most 10 nodes.
- Every node value is an integer from -99 to 99. Values may repeat.
