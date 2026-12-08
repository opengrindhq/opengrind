You get the head of a linked list and the root of a binary tree. Decide whether the values of the list can be read, in order, along a path in the tree that only goes downward.

A downward path starts at some node. Each step moves from a node to its left child or to its right child. The list matches a path when its first value sits on the starting node and each later value sits on the next node down, in order. The path may start at any node in the tree, not only at the root.

Return `true` if the list matches such a path, and `false` otherwise.

## Constraints

- The tree has between 1 and 2,500 nodes.
- The list has between 1 and 100 nodes.
- Every value in the list and in the tree is between 1 and 100.
