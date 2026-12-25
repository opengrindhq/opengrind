You get the head of a linked list and the root of a binary tree. Decide whether the list can be read, in order, along a path in the tree that only goes down.

The path may start at any node of the tree, not only at the root. Its first node holds the first list value. Each later list value sits on a child, left or right, of the node before it. No level is skipped. The path may stop at any node once the whole list is read.

Return `true` if there is such a path, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 2,500 nodes.
- The list has between 1 and 100 nodes.
- Every value in the list and in the tree is between 1 and 100. Values may repeat.
