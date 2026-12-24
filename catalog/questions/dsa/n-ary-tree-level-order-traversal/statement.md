In an n-ary tree, each node holds a value and any number of children, kept in order from left to right. The depth of a node is how many steps it is below the root, so the root is at depth 0.

You are given the root node. Return the values grouped by depth, from depth 0 down to the deepest. Inside a group, list the values from left to right as the nodes sit in the tree. All children of one node come before the children of any node to its right at the same depth.

Values may repeat, and every node counts. For an empty tree, return an empty list.

The picture below shows the first example.

<figure data-figure="question"></figure>

The tests write a tree as a list with one entry for each node, the root first. Each entry is `[value, children]`, where `children` gives the positions of its children in that list.

## Constraints

- The tree has between 0 and 10,000 nodes.
- Each value is an integer from 0 to 10,000.
- The longest path from the root holds at most 1000 nodes.
