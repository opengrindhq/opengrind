You are given the head of a singly linked list whose values are in ascending order from first to last. Equal values may repeat.

Build a binary search tree that holds exactly these values, one node per list node. In a binary search tree, every value in a node's left subtree is no bigger than the node's value, and every value in its right subtree is no smaller.

The tree must also be height-balanced: for every node, the heights of its left and right subtrees differ by at most one.

Several trees can satisfy these rules for the same list. Return the root of any one of them. An empty list gives an empty tree.

## Constraints

- The number of nodes is between 0 and 2 * 10^4.
- Each node's value is between -10^5 and 10^5.
- The list is sorted in ascending order.
