Consider a binary tree whose top node is the root. Each node may have a left child, a right child, both, or neither.

A zigzag path goes downward from a node. Its first step goes to a child, either the left or the right. Each later step goes to a child on the opposite side from the step before it, so a left step is followed by a right step, and a right step by a left step. The path stops when the next side has no child.

The length of a zigzag path is the number of steps it takes. A path that is a single node has length 0.

Return the length of the longest zigzag path in the tree. The path may start at any node.

## Constraints

- The number of nodes in the tree is in the range `[1, 5 * 10^4]`.
- `1 <= Node.val <= 100`
