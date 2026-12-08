A binary tree is a set of nodes, each with at most two children: a left child and a right child. The tree is given by its root.

Look at one row of the tree at a time, where a row holds every node at the same depth. The width of a row is the number of spots from its leftmost node to its rightmost node, counted in the spots a full tree would have on that row. Both of those nodes' spots count, and so does every empty spot between them. Empty spots beyond them do not. A row with a single node has width 1.

Return the largest width of any row. The answer fits in a 32-bit signed integer.

## Constraints

- The tree has between 1 and 3000 nodes.
- Each node's value is between -100 and 100.
