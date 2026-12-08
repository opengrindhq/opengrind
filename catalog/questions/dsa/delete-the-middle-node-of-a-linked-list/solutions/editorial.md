## Count the nodes, then walk to the middle

Walk the list once and count the nodes, `n` of them. The middle is at position `n / 2`, rounded down. Walk again to the node just before it and skip over the next node. If the middle is the first node, return the second node as the new head. This is O(n) time and O(1) extra space, but it reads the whole list twice.

## Fast and slow walkers

Start two walkers at the head. The fast one moves two steps for each step of the slow one, and you keep the node just behind the slow one. When the fast walker can go no further, the slow walker is on the middle node, because it has covered half the distance. Skip that node using the node behind it. This is O(n) time, one pass, and O(1) extra space.

On the first example, `[10, 20, 30, 40, 50]`:

| Step | Fast walker | Slow walker | Node behind slow |
|---|---|---|---|
| Start | position 0 (10) | position 0 (10) | none |
| 1 | position 2 (30) | position 1 (20) | position 0 (10) |
| 2 | position 4 (50) | position 2 (30) | position 1 (20) |

The fast walker is now on the last node with nothing after it, so the loop stops. The slow walker is on 30, and the node behind it is 20. Link 20 to 40, and the list is `10, 20, 40, 50`.
