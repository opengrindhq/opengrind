Place each node of a binary tree on a grid. The root is at column 0, row 0. A left child is one column to the left of its parent, and a right child is one column to the right. Both are one row below the parent.

<figure data-figure="question"></figure>

Return one list of values for each column, from the leftmost column to the rightmost. Inside a column, list the values from the top row down. When nodes share both a row and a column, list the smaller value first. Equal values are all listed.

The tree is given in level order, with `null` for a missing child.

## Constraints

- The number of nodes is between 1 and 1000.
- Each node's value is between 0 and 1000. Values can repeat.
