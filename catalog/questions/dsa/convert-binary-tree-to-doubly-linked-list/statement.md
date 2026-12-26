You are given the `root` of a binary tree. Each node has an integer value, a left child and a right child. A missing child is null.

Turn the tree into a doubly linked list in place: reuse the same nodes and change only their pointers.

- **Order:** a node comes after everything in its left subtree and before everything in its right subtree.
- **Pointers:** each node's right pointer leads to the next node, and its left pointer leads to the previous one. The first node's left pointer and the last node's right pointer are null.

<figure data-figure="question"></figure>

Return the head of the list, which is its first node. If the tree is empty, return null.

The tree is given level by level, with null for a missing child. Values may repeat. The tests read the list from the head you return, following right pointers, and check that every left pointer leads back to the node before.

## Constraints

- `0 <= number of nodes <= 10^5`
- `-10^4 <= Node.val <= 10^4`
