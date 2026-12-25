You are given the root of a binary tree. Every node holds a different whole number.

Nodes at the same distance from the root form a level. A level is read from left to right.

In one operation, pick any two nodes on the same level and swap their values. The nodes themselves stay where they are.

<figure data-figure="question"></figure>

Return the smallest number of operations after which every level reads in strictly increasing order.

## Constraints

- `1 <= number of nodes <= 10^5`
- `1 <= Node.val <= 10^5`
- All values in the tree are different.
