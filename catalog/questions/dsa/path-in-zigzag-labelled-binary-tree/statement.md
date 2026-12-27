Picture a binary tree that never ends: every node has two children. Its nodes are labelled row by row, starting with 1 at the root.

- Row 1 holds label 1, row 2 holds labels 2 and 3, and row 3 holds labels 4 to 7. In general, row `r` holds the labels from `2^(r-1)` to `2^r - 1`.
- Odd rows (1, 3, 5 and so on) are labelled from left to right.
- Even rows (2, 4, 6 and so on) are labelled from right to left.

<figure data-figure="question"></figure>

Given the label of one node, return the labels on the path from the root to that node, in that order. The path includes both the root and the node itself.

## Constraints

- `1 <= label <= 10^6`
