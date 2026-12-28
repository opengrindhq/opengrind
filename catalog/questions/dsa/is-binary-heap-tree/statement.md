You are given the root of a binary tree of integers. Decide whether the tree is a binary heap.

A binary heap follows two rules:

1. **Shape.** The tree is complete. Every level is full except possibly the last, and the last level is filled from the left with no gaps.
2. **Order.** Either every parent is greater than each of its children (a max-heap), or every parent is less than each of its children (a min-heap). A parent equal to its child breaks both.

Return true if the tree follows both rules, and false otherwise. A tree with a single node is a binary heap.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^9 <= value of each node <= 10^9`
- Values can repeat.
