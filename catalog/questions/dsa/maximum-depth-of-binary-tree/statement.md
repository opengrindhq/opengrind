A binary tree is given as a list of its values, written one level at a time from the top. The first entry is the root. Each node has a left child and a right child, and a missing child is written as `null`, and a missing node has no entries for children of its own. Trailing `null` entries are left out.

Return the depth of the tree: the number of nodes on the longest chain that starts at the root and ends at a node with no children. An empty tree has depth `0`.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `0` and `10^4` nodes.
- `-100 <= value <= 100` for every node.
