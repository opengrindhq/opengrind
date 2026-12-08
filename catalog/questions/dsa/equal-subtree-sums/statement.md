You are given a binary tree. Each node holds an integer, which can be negative or zero.

For each node, look at the two subtrees below it: the left subtree is the tree rooted at the node's left child, and the right subtree is the tree rooted at its right child. The sum of a subtree is the total of every value in it. An empty subtree sums to 0.

A node passes the test when its own value equals the sum of its left subtree and also equals the sum of its right subtree. A leaf therefore passes only when its own value is 0.

Return how many nodes pass the test.

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^4 <= value of each node <= 10^4`
- Every subtree sum has an absolute value of at most `10^9`.
