Each node of an n-ary tree holds a value and any number of children, kept in a fixed left-to-right order. The root is the only node at depth 0. The children of a node are one level deeper than it.

Return the values grouped by depth, starting with the root's depth. Inside each group, list the values in left-to-right order. A group's order follows the order of the nodes above it, so the children of the first node come before the children of the second.

An empty tree has no depths, so the answer is an empty list.

## Constraints

- The number of nodes is between `0` and `10^4`.
- `0 <= Node.val <= 10^4`
- The height of the tree is at most `1000` levels.
