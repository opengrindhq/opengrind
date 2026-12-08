You are given a binary tree through its root. Take any node: its subtree is that node together with everything hanging below it. The subtree sum of a node is the total of every value inside its subtree.

Find the subtree sum that appears most often when you check every node in the tree. If several sums are tied for the highest count, return every one of them, in any order.

## Constraints

- The number of nodes in the tree is in the range `[1, 10^4]`.
- `-10^5 <= Node.val <= 10^5`
