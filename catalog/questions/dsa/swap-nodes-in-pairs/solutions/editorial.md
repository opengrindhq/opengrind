## Relink each pair in place

Put a dummy node in front of the list. It makes the first pair look like every other pair, so there is no special case for the head.

The node in front of the current pair is the only thing to remember. For a pair `first, second`, three links change. The node in front points at `second`. `second` points at `first`. `first` points at whatever followed the pair. Then the node in front moves to `first`, which is now the last node of the swapped pair, and the same steps repeat.

The loop stops when fewer than two nodes are left. A single node at the end has no partner, so it is never touched and stays last.

Take `[7, 4, 9, 2, 5]`:

| Pair | Before | After |
|---|---|---|
| 1 | 7, then 4 | 4, then 7 |
| 2 | 9, then 2 | 2, then 9 |
| left over | 5 | 5 stays last |

The answer is `[4, 7, 2, 9, 5]`.

Each node is visited once, and each pair costs a fixed number of link changes. The time is O(n) for a list of n nodes. Only a few pointers are used, so the extra space is O(1).
