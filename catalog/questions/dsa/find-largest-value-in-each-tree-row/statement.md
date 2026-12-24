You are given the root of a binary tree. Each node holds an integer, which can be negative, and values may repeat.

The root is alone in row 0. Its children are in row 1, their children in row 2, and so on.

Return a list with the largest value in each row, from the top row down. An empty tree has no rows, so return an empty list.

<figure data-figure="question"></figure>

In the examples the tree is written as a list, one row at a time from the top, each row left to right. `null` marks a missing child. A missing node has no entries of its own, and `null` entries at the end are left out.

## Constraints

- The number of nodes is between `0` and `10^4`.
- Every value fits in a 32-bit signed integer: `-2^31 <= value <= 2^31 - 1`.
