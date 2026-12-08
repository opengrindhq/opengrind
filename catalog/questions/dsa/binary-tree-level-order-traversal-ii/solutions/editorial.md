## Scan the tree once for each depth

Start at depth 0. Walk the whole tree and collect the nodes at that depth, left to right. Then do the same for depth 1, depth 2, and so on. Stop at the first depth with no nodes, and reverse the groups. Each walk visits every node above the current depth, so the total work is O(n × h) time, where h is the height of the tree. The stack holds at most h entries, so the space is O(h).

## Breadth-first, then reverse

Keep the current row of nodes. Read their values into a new group, then collect their children, left before right, as the next row. Repeat until a row has no nodes. Each node joins exactly one row, so the time is O(n). The rows come out from the root down, so reverse the list of rows once at the end. The space is O(n) for the rows.

On the first example, `[4, 2, 6, 1, 3]`:

| Row | Nodes | Group saved |
|---|---|---|
| 1 | 4 | `[4]` |
| 2 | 2, 6 | `[2, 6]` |
| 3 | 1, 3 | `[1, 3]` |

The next row is empty, so the walk stops. The saved groups are `[4], [2, 6], [1, 3]`. Reversed, they are `[1, 3], [2, 6], [4]`, which is the answer.
