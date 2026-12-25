You are given the root of a binary tree. A node's subtree is the node itself and everything below it.

The average of a subtree is the sum of its values divided by the number of its nodes, rounded down to a whole number.

Return how many nodes hold a value equal to the average of their own subtree.

The tree is given as a level-order list, with `null` for a missing child. The picture below shows the first example, where four nodes match.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `1` and `1000` nodes.
- `0 <= Node.val <= 1000`. Values can repeat.
