## Sweep one level at a time

Keep the nodes of the current level in a list, from left to right. The first entry is the leftmost node, and the last entry is the rightmost. Write the first entry. If the list has more than one node, write the last entry too. A level with a single node is written once, since both corners are the same node.

To reach the next level, go through the current list in order, and add each node's left child and then its right child, when they exist. Children come out in the same left-to-right order as their parents, so the next list is ordered too.

Walkthrough on the first example, the tree with root 5:

| Level | Nodes, left to right | Written |
|---|---|---|
| 1 | 5 | 5 |
| 2 | 2, 9 | 2, 9 |
| 3 | 4, 7 | 4, 7 |
| 4 | 1 | 1 |

Level 4 has one node, so 1 is written once. The answer is 5, 2, 9, 4, 7, 1.

Complexity: every node is put into a level list once, so the time is O(n). Only the current and next level are held at once, so the space is O(n) in the worst case, when one level is very wide.
