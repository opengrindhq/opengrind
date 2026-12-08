Each node of a binary tree is placed on a grid. The root sits at column 0 and row 0. A left child sits one column to the left of its parent and one row lower. A right child sits one column to the right of its parent and one row lower.

Return the values grouped by column, from the leftmost column to the rightmost. Inside a column, list the values from the top row down. When two nodes share both a row and a column, list the smaller value first.

The tree is given in level order, with `null` for each missing child.

## Constraints

- The number of nodes is between 1 and 1000.
- Each node's value is between 0 and 1000.
