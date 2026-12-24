You are given the head of a singly linked list of integers. The values are in ascending order from first to last, and equal values may repeat.

<figure data-figure="question"></figure>

Build a binary search tree that holds exactly these values, one node per list node. In a binary search tree, every value in a node's left subtree is no bigger than the node's value, and every value in its right subtree is no smaller.

The tree must also be height-balanced: at every node, the heights of the left and right subtrees differ by at most one.

Often several trees fit these rules. Return the root of any one of them. An empty list gives an empty tree.

## Constraints

- The number of nodes is between 0 and 2 * 10^4.
- Each node's value is between -10^5 and 10^5.
