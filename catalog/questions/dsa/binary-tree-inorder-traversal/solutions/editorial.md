## Explicit stack

The order is: the left side, then the node, then the right side. A recursive function does exactly that, and it is the natural first answer. Here is a loop that does the same with a stack.

Start at the root. Walk left as far as you can, pushing every node you pass. When you cannot go further left, pop the top node. Its left side is finished, so record its value. Then move to its right child and repeat the walk down that child's left side. Stop when the stack is empty and there is no node left to visit.

Take the tree `5, 3, 8, 1, 4, 7, 9`, with 5 at the root, 3 and 8 under it, and 1 and 4 under 3, 7 and 9 under 8:

| Step | Action | Stack (top on the right) | Recorded |
|---|---|---|---|
| 1 | walk left from 5 | 5, 3, 1 | |
| 2 | pop 1, record | 5, 3 | 1 |
| 3 | pop 3, record, move to 4 | 5, 4 | 1, 3 |
| 4 | pop 4, record | 5 | 1, 3, 4 |
| 5 | pop 5, record, move to 8 | 8, 7 | 1, 3, 4, 5 |
| 6 | pop 7, record | 8 | 1, 3, 4, 5, 7 |
| 7 | pop 8, record, move to 9 | 9 | 1, 3, 4, 5, 7, 8 |
| 8 | pop 9, record | | 1, 3, 4, 5, 7, 8, 9 |

Each node is pushed once and popped once, so the time is O(n). The stack holds at most one path down the tree at a time, so the extra space is O(h), the height.
