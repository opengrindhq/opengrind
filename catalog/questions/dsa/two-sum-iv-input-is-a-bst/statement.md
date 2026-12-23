In a binary search tree, every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

You get the root of such a tree and an integer `k`. Return `true` if two different nodes hold values that add up to `k`, and `false` if no two do.

The two nodes can be anywhere in the tree. One node can't be used twice.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10^4 nodes.
- Every node value is between -10^4 and 10^4, and no two nodes share a value.
- `-10^5 <= k <= 10^5`
