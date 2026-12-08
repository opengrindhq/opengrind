## Shift the values, then cut the tail

Walk from the given node to the last node. At each step, copy the next node's value into the current node. Afterwards the last two nodes hold the same value, so the final node is cut off. This is correct and fast enough for 1000 nodes. It is O(n) time and O(1) space, but it touches every node after the one removed.

## Copy the next node into this one

The removed value can simply be overwritten. Copy the value of the next node into the given node, then link the given node past the next node. The next node is no longer reachable, so the list is one node shorter, and the other values keep their order. O(1) time, O(1) space.

Take example 2, with the values -7, 12, 0, 5, 9 and the node holding 5 to remove. Copy 9 into that node, which now holds 9, followed by the old 9 node. Link it past that old node. The list reads -7, 12, 0, 9, which is the answer.

The guarantee that the node is not the last one matters. A last node has no next node to copy from, so the trick cannot work there. Without the head, nothing else can unlink it.
