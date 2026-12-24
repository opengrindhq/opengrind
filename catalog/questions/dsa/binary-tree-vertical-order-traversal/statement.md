Read the values of a binary tree column by column. The root is in column 0. A left child is one column to the left of its parent, and a right child is one column to the right.

<figure data-figure="question"></figure>

Return one list of values for each column, from the leftmost column to the rightmost. Inside a column, list the values from the top row down. When nodes share both a row and a column, list them from left to right as they stand in the tree, whatever their values.

If the tree is empty, return an empty list. The tree is given in level order, with `null` for a missing child.

## Constraints

- The number of nodes is between 0 and 100.
- Each value is an integer between -100 and 100. Values can repeat.
