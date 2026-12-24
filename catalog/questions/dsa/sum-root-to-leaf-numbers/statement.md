You are given the root of a binary tree. Each node holds one digit, from 0 to 9. A **leaf** is a node with no children.

Every path from the root down to a leaf spells a number. Read its digits in order, with the root's digit first. Leading zeros don't count, so the path 0, 3 spells 3.

Return the sum of the numbers spelled by all the root-to-leaf paths. If the tree is a single node, the answer is that node's digit.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 1000 nodes.
- Every node value is an integer from 0 to 9.
- The sum fits in a 32-bit signed integer.
