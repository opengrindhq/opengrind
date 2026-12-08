## Queue, one depth at a time

Nodes at the same depth belong in the same group, and they must be read left to right. A first-in, first-out queue gives exactly that: it hands nodes back in the order they were added. So add the root, then work one depth at a time.

Before taking nodes off, note how many are in the queue. That count is this depth's size, because every node already in the queue sits at the current depth. Take that many, record their values as one group, and add each one's children to the back. Those children form the next depth.

On the first example, `9` goes in first. Its children `4`, `5` and `8` form depth 1. Then the queue holds those three; taking them off gives `1` and `2` from `4`, and `3` from `5`. The groups are `[9]`, `[4, 5, 8]` and `[1, 2, 3]`.

Every node is queued once and taken off once, so the time is O(n). The queue holds at most one depth's worth of nodes plus the next depth's children, so the space is O(n) in the worst case.
