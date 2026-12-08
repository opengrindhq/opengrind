You are given the root of a complete binary search tree. Every value in the tree is a different integer.

Change the values so the tree becomes a min-heap with the same shape. In a min-heap, every node holds a value smaller than the values in its children.

Make the new values this way: sort all the values in ascending order, then write them into the nodes one row at a time, top row first and left to right within each row. The smallest value goes on the root.

Return the preorder traversal of the changed tree: visit a node, then its left subtree, then its right subtree.

## Constraints

- `2 <= number of nodes <= 10^5`
- `-10^9 <= value <= 10^9`
- All values are distinct.
