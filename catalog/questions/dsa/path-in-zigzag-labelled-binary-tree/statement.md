Imagine a binary tree with no bottom: every node has two children, and the tree keeps growing below the root. Number its nodes row by row, starting with the root as label 1. Row 1 holds label 1, row 2 holds labels 2 and 3, row 3 holds labels 4 to 7, and in general row `r` holds the labels from `2^(r-1)` up to `2^r - 1`. Rows 1, 3, 5 and so on are filled from left to right. Rows 2, 4, 6 and so on are filled from right to left.

You are handed one node's number. Return the numbers on the path from the root down to that node, in order from the root.

## Constraints

- `1 <= label <= 10^6`
