You get the root of a binary tree. Each node holds an integer and may have a left child and a right child. Values may repeat.

The depth of a node is how many steps it is below the root, so the root is at depth 0. Group the values by depth, each group from left to right. Return the groups from the deepest depth up to the root, so the root's group comes last. An empty tree gives an empty list.

<figure data-figure="question"></figure>

The tests write the tree as a list, one depth at a time from the top. After the root come the two child slots of each node in turn, with `null` for a missing child. A missing node has no slots of its own, and trailing `null` entries are left out.

## Constraints

- The tree has between 0 and 2000 nodes. An empty tree is given as `[]`.
- Each node value is an integer from -1000 to 1000.
