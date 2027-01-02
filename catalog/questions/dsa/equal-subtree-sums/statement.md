You are given a binary tree. Each node holds an integer, which can be negative or zero, and values can repeat.

Every node has two sides. Its left side is the whole subtree rooted at its left child, and its right side is the whole subtree rooted at its right child. The sum of a side is the total of every value in it. An empty side sums to 0.

A node passes when its own value equals the sum of its left side and also equals the sum of its right side. So a leaf passes only when it holds 0.

<figure data-figure="question"></figure>

Return how many nodes pass.

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^4 <= value of each node <= 10^4`
- Every subtree sum has an absolute value of at most `10^9`.
