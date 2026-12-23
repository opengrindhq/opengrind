You are given the root of a binary tree and two values in it, `start_value` and `dest_value`. Return the shortest walk from the start node to the destination node, as a string with one letter for each move:

- `L`: go down to the left child.
- `R`: go down to the right child.
- `U`: go up to the parent.

<figure data-figure="question"></figure>

The values are in no particular order.

## Constraints

- The tree has n nodes, with n from 2 to 100,000.
- Every node holds a different value, from 1 to n.
- The start and destination values are both in the tree, and they are different.
