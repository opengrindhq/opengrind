You are given the root of a binary tree. Replace each node's number with the total of its cousins' numbers, and return the root of the same tree.

Two nodes are cousins when they are on the same level and have different parents. So two children of the same parent are siblings, never cousins.

<figure data-figure="question"></figure>

Every total uses the numbers the tree held at the start, before any was replaced. A node with no cousins gets 0. The shape of the tree does not change.

## Constraints

- The number of nodes is in the range `[1, 10^5]`.
- `1 <= Node.val <= 10^4`
