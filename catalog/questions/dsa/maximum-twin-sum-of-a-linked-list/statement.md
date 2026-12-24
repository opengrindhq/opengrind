You are given the head of a linked list with an even number of nodes, `n`. Number the nodes from 0, starting at the head.

Node `i` and node `n - 1 - i` are **twins**: they are equally far from the two ends. So the first node is the twin of the last, the second is the twin of the second-last, and so on.

<figure data-figure="question"></figure>

The **twin sum** of a pair is the sum of the values of its two nodes. Return the largest twin sum.

## Constraints

- The number of nodes `n` is even and `2 <= n <= 10^5`.
- `1 <= Node.val <= 10^5` for every node. Values may repeat.
