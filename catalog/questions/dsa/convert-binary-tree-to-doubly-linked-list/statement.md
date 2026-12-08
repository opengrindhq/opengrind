You are given the root of a binary tree. Each node has an integer value, a left child and a right child. A missing child is null.

Convert the tree into a doubly linked list in place, reusing its nodes. Each node's right pointer becomes its next pointer, and its left pointer becomes its previous pointer. The first node has no previous node, and the last node has no next node.

The list must visit the nodes in the order of a walk that handles the left subtree first, then the node itself, then the right subtree. Return the head of the list, which is the first node in that order. If the tree is empty, return null.

The tree is given as a level-order list of values, where null marks a missing child. The tests read the list by starting at the returned head and following right pointers, and they fail an answer whose left pointers don't point back.

## Constraints

- `0 <= number of nodes <= 10^5`
- `-10^4 <= Node.val <= 10^4`
