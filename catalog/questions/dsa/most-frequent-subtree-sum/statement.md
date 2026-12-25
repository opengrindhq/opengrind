You are given the root of a binary tree. Each node holds an integer, and values may repeat.

The subtree of a node is that node together with everything below it. Its subtree sum is the total of all the values in it. Every node has one, and the root's is the sum of the whole tree.

<figure data-figure="question"></figure>

Return a list that holds the subtree sum that comes up most often. If several sums tie for the highest count, the list holds each of them once, in any order.

## Constraints

- The tree has between `1` and `10^4` nodes.
- `-10^5 <= Node.val <= 10^5`
