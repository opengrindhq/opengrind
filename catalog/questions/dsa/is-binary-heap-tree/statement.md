You are given the root of a binary tree of integers. Decide whether the tree is a binary heap.

A binary heap has two properties:
1. It is complete. Every level is full except possibly the last, and the last level is filled from the left with no gaps.
2. Its order is consistent. Either every parent is greater than both of its children (a max-heap), or every parent is less than both of its children (a min-heap). Equal values do not count as greater or less.

Return true if the tree is a binary heap, and false otherwise.

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^9 <= value of each node <= 10^9`
