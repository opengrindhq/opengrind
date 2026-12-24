You are given the root of a binary tree. Each node may have a left child, a right child, both, or neither.

A zigzag path starts at any node and goes down, one child at a time. The first step may go left or right. After that, each step must go to the opposite side from the step before it.

The length of a path is its number of steps, so a path of one node has length 0.

Return the length of the longest zigzag path in the tree.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes in the tree is in the range `[1, 5 * 10^4]`.
- `1 <= Node.val <= 100`
