You are given the root of a complete binary search tree. Every node holds a different integer.

- **Search tree:** every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger.
- **Complete:** every row is full, except that the last row may stop early. Its nodes are as far left as possible.

Change the values so the tree becomes a min-heap, where every node is smaller than its children. No node moves, so the shape stays the same.

Many min-heaps can hold these values. Make this one: the smallest value goes on the root, and the values then rise row by row from the top, left to right within each row.

Return the new values in preorder: a node, then its left subtree, then its right subtree.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

Trees are written row by row from the top.

## Constraints

- `2 <= number of nodes <= 10^5`
- `-10^9 <= value <= 10^9`
- All values are distinct.
