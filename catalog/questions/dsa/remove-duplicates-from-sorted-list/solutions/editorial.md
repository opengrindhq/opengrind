## Relink as you go

Because the list is sorted, every copy of a value sits in one run of neighbours. So you only need to ask one question of each node: does the node after me hold the same value?

Keep a single pointer, `node`, that starts at the head. Look at `node.next`. If it has the same value as `node`, skip it by pointing `node.next` at the node after it, and check again. If the value is new, move `node` forward. Stop when `node` has no next node. The head never changes, so return it at the end.

Take the list `-1, -1, -1, 0, 2, 2`:

| Step | Node | Next node | Action | List now |
|---|---|---|---|---|
| 1 | -1 | -1 | equal, relink past it | -1, -1, 0, 2, 2 |
| 2 | -1 | -1 | equal, relink past it | -1, 0, 2, 2 |
| 3 | -1 | 0 | new value, move on | -1, 0, 2, 2 |
| 4 | 0 | 2 | new value, move on | -1, 0, 2, 2 |
| 5 | 2 | 2 | equal, relink past it | -1, 0, 2 |
| 6 | 2 | none | stop | -1, 0, 2 |

Each node is visited once and each relink removes one node for good, so the time is O(n). Only a pointer is needed, so the extra space is O(1).
