## Collect every value and sort

Visit every node and write its value down. Sort the list and return the entry at position k - 1. Visiting all n nodes and sorting costs O(n log n) time, and the list costs O(n) space. It is correct, and at 10,000 nodes it is quick, but it ignores the order the tree already has.

## Walk in order and stop at k

A search tree is ordered, so a walk that visits the left side, then the node, then the right side, reads the values from smallest to largest. Keep the walk with an explicit pile of nodes waiting to be visited. Each time a node is recorded, add one to a count. When the count reaches k, that node's value is the answer, and the walk stops.

Take the tree `6, 2, 9, 1, 4, 8, 10` with k = 4.

| Step | Action | Pile (top on the right) | Count | Value |
|---|---|---|---|---|
| 1 | walk left from 6 | 6, 2, 1 | | |
| 2 | record 1 | 6, 2 | 1 | 1 |
| 3 | record 2, move to its right child 4 and walk left | 6, 4 | 2 | 2 |
| 4 | record 4 | 6 | 3 | 4 |
| 5 | record 6 | | 4 | 6 |

The count reaches 4 at the node 6, so the answer is 6. The walk never visited 8, 9 or 10.

Every node is pushed and popped at most once, and the walk stops after k records, so the time is O(h + k), where h is the height of the tree. The pile holds at most one path down the tree, so the space is O(h).
