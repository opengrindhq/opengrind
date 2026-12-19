A binary tree is given by its root node. Each node holds an integer and may have a left child and a right child. Values may repeat.

The tree is written as a list, one depth at a time from the top, each depth left to right. The first entry is the root. Then come the two child slots of each node in turn, with `null` for a missing child. A missing node has no slots of its own, and trailing `null` entries are left out.

The depth of a node is how many steps it is below the root, so the root is at depth 0. Return the values grouped by depth: the root's group first, then depth 1, and so on. List each group's values from left to right. Return an empty list for an empty tree.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 0 and 2000 nodes.
- Each value is between -1000 and 1000, inclusive.
