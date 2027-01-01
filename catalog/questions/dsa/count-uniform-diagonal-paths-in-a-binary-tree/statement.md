You are given the root of a binary tree. Each node holds an integer.

A diagonal is a line of nodes going down to the right. It starts at the root or at any left child. From there it steps from each node to its right child, and it ends at the first node with no right child. A diagonal is always the whole line, so a part of it is not a diagonal of its own.

<figure data-figure="question"></figure>

A diagonal counts when it has at least two nodes and all of its values are equal. Return how many diagonals count.

The tree is given as a list in level order: the root first, then the children of each node from left to right, with `null` for a missing child. An empty tree is an empty list, and its answer is 0.

## Constraints

- `0 <= number of nodes <= 100,000`
- `0 <= value <= 10,000`. Values can repeat.
