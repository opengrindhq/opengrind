## Recursive walk

The order is written straight into the code. Visit the left subtree, then the right subtree, then record the node. Each call handles one node, so the time is O(n). The recursion goes as deep as the tree, so the extra space is O(h). With at most 100 nodes this is always fast, and it is the answer to give first. The follow-up asks for a loop instead.

## Root, right, left, then reverse

Walk the tree in the mirror order: record the node, then go into its right side, then its left side. Reverse the list you collect, and you get the postorder list. Each node is pushed and popped once, so the time is O(n). The list and the stack take O(n) space.

## Last visited node on a stack

Walk down the left side, pushing each node on a stack. Look at the top node. If its right child exists and has not been recorded yet, walk into that child the same way. Otherwise the top node's whole subtree is done: record it, and remember it as the last recorded node. The check "is the right child the last recorded node" says the right side has just finished.

Take example 1: a tree with 8 at the root. Its left child is 3, with children 1 and 6. Its right child is 10, with a right child of 14:

| Step | What happens | Recorded so far |
|---|---|---|
| 1 | Walk left from 8 to 1. Node 1 has no right child, so record it. | 1 |
| 2 | Node 3 has a right child, 6, not yet recorded. Walk into 6. It has no right child, so record it. | 1, 6 |
| 3 | Node 3's right child, 6, was recorded last, so record 3. | 1, 6, 3 |
| 4 | Node 8 has a right child, 10, not yet recorded. Walk into 10, then into its right child 14, a leaf. Record 14. | 1, 6, 3, 14 |
| 5 | Node 10's right child, 14, was recorded last, so record 10. | 1, 6, 3, 14, 10 |
| 6 | Node 8's right child, 10, was recorded last, so record 8. | 1, 6, 3, 14, 10, 8 |

Each node is pushed once and popped once, so the time is O(n). The stack holds one path down the tree at a time, so the extra space is O(h), the height.
