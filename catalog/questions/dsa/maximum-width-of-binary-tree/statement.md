You are given the `root` of a binary tree. Each node has at most two children, a left one and a right one.

A row of the tree is all the nodes at the same depth. Picture the row as a full tree would have it, with a spot for every node that could be there. The width of the row is the number of spots from its leftmost node to its rightmost node. Both ends count, and so does every empty spot between them. Empty spots outside them do not.

Return the largest width of any row.

In the picture below, the third row has nodes 1 and 3 with one empty spot between them. Its width is 3, and no row is wider.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 3,000 nodes.
- Each node's value is an integer between -100 and 100. Values may repeat.
- The answer fits in a 32-bit signed integer.
