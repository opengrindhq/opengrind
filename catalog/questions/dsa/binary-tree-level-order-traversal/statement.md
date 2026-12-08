A binary tree is given by its root node. Each node holds an integer and may have a left child and a right child. The tree is passed as a list in level order: the root first, then the two child slots of each node in turn, with `null` marking a missing child. Trailing `null` entries are left out.

Return the values of the tree grouped by depth. The root is the first group, its children the second, and so on. Within each group, list the values from left to right. Return an empty list for an empty tree.

## Constraints

- The tree has between 0 and 2000 nodes.
- Each value is between -1000 and 1000, inclusive.
