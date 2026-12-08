You are given the root of a binary tree. Each node holds an integer value. The tree is given in level order, with null for each missing child.

Every node has a mirror. The mirror of the root is the root itself. For any other node, its mirror is found by starting at the root and following the same moves as that node, except that each left move becomes a right move and each right move becomes a left move. Since every node has a mirror, the left and right subtrees of the root have the same shape, one reflected onto the other.

For every node, multiply its value by the value of its mirror. Return the sum of these products over all nodes, modulo 1000000007.

## Constraints

- `1 <= number of nodes <= 10^5`
- `0 <= value of each node <= 10^4`
- Every node has a mirror in the tree.
