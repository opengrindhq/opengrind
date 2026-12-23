You are given the `root` of a binary tree. Each node holds an integer, which may be negative. Among its subtrees that are binary search trees, find the largest sum of node values, and return that sum.

A subtree is a node together with everything below it. In a binary search tree, this holds at every node: all values in its left subtree are strictly smaller than its own, and all values in its right subtree are strictly larger.

An empty tree also counts as a binary search tree, with sum 0. So the answer is never negative.

The picture below shows the last example.

<figure data-figure="question"></figure>

Values may repeat in the tree. The tree is given as a level-order list, with `null` for a missing child.

## Constraints

- `1 <= number of nodes <= 4 * 10^4`
- `-4 * 10^4 <= Node.val <= 4 * 10^4`
