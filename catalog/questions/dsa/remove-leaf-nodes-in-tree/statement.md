You are given a tree as one flat list of whole numbers. A node can have any number of children.

The first number is the root's value. After it, each node has an entry: how many children it has, then the values of those children, from left to right. The entries come level by level from the top, and from left to right within a level.

A leaf is a node with no children. The root is a leaf too when it has no children. Remove all the leaves of the given tree at once. Every other node stays, even if all of its children were leaves.

Return what is left, one list per level from the top. Each list holds that level's values from left to right. If nothing is left, return an empty list.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 50000`
- `1 <= each node value <= 10000`. Values can repeat.
- The list always describes one valid tree: every child count is at least 0, and the counts match the values that follow.
