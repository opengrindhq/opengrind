You are given the root of a binary tree. Each node holds one bit, 0 or 1. A **leaf** is a node with no children.

Every path from the root down to a leaf spells a binary number. Read its bits in order, with the root's bit first, as the most significant one. The path 1, 0, 1 spells 101, which is 5. Leading zeros don't count, so the path 0, 1, 1 spells 3.

Return the sum of the numbers spelled by all the root-to-leaf paths. If the tree is a single node, the answer is that node's bit.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 1000 nodes.
- Every node value is 0 or 1.
- The sum fits in a 32-bit signed integer.
