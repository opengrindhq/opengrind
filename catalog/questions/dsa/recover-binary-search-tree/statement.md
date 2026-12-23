You are given the `root` of a binary search tree with a mistake in it. In a binary search tree, every value in a node's left side is smaller than the node's value, and every value in its right side is larger. Here the values of exactly two nodes were swapped, so the tree breaks that rule.

Swap those two values back. Do not change the shape of the tree: every node stays where it is, and only the two values move.

<figure data-figure="question"></figure>

The function returns nothing. The changed tree is the result.

## Constraints

- The number of nodes is in the range `[2, 1000]`.
- `-2^31 <= Node.val <= 2^31 - 1`
- All values in the tree are distinct.
