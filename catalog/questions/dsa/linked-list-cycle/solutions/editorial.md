## Remember every node

Walk the list and put each node in a set. If the next node is already in the set, you have come back to a node you passed earlier, so the list loops. If the walk ends at an empty link, it does not.

This is correct and easy to explain. It keeps one entry for every node, so it takes O(n) time and O(n) space for n nodes.

## Fast and slow pointers

Start two pointers at the head. The slow one moves one node per step, and the fast one moves two. If the list ends, the fast pointer reaches an empty link first and there is no loop. If the list loops, the fast pointer gets into the loop first, and then it gains one node on the slow pointer at each step. So the two must land on the same node.

This takes O(n) time and O(1) space: two pointers and no memory per node.

## A walk-through

Take the list 7, 14, -2, 9, 5, where the last node links back to the node at index 2. The pointers move like this:

| Step | Slow | Fast |
|---|---|---|
| Start | 7 (index 0) | 7 (index 0) |
| 1 | 14 (index 1) | -2 (index 2) |
| 2 | -2 (index 2) | 5 (index 4) |
| 3 | 9 (index 3) | 9 (index 3) |

The pointers meet on the node 9, so the list loops.
