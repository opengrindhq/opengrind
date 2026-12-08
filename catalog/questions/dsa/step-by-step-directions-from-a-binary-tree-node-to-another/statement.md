A binary tree has n nodes, and every node holds a different value from 1 to n. You get the root, a start value and a destination value. Both values are in the tree, and they differ.

Picture yourself standing on the start node. You may take three kinds of step:

- `L`: go down to the left child.
- `R`: go down to the right child.
- `U`: go up to the parent.

Return the steps of the shortest walk from the start node to the destination node, as one string made only of the letters `U`, `L` and `R`.

## Constraints

- The tree has between 2 and 100,000 nodes.
- Values are unique and run from 1 to n.
- The start value and the destination value are both in the tree, and they are different.
