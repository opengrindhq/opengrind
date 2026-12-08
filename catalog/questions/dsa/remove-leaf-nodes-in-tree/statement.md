You are given a generic tree as one flat list of whole numbers. The first number is the root's value. After that, each node in level order is described by its number of children followed by those children's values.

Remove every leaf of the tree: a node with no children. The root is a leaf too when it has no children. Remove all the leaves of the given tree at once. A node that is not a leaf stays, even when all of its children were leaves and have been removed.

Return the remaining tree level by level: one list per level, holding that level's values from left to right. If nothing is left, return an empty list.

## Constraints

- `1 <= number of nodes <= 50000`
- `1 <= each node value <= 10000`
- The list always describes one valid tree: every child count is at least 0, and the counts match the values that follow.
