## Walk one level at a time

Every node sits on exactly one level, so all the level sums can be built in one pass. Keep a queue of the nodes on the current level. Add up their values, then queue their children, which form the next level. When a level is done, compare its sum with the best one so far. Replace the best only when the new sum is strictly larger, so a tie keeps the smaller level.

The walk visits each node once and adds it once: O(n) time. The queue holds at most one level's worth of nodes at a time, so the space is O(n) in the worst case, when the widest level holds most of the tree.

On the first example, `[4, 2, 9, 3, null, null, 6]`:

| Level | Nodes | Sum | Best so far |
|---|---|---|---|
| 1 | 4 | 4 | level 1 (4) |
| 2 | 2, 9 | 11 | level 2 (11) |
| 3 | 3, 6 | 9 | level 2 (11) |

Level 2 has the largest sum, so the answer is 2.
