## Pour one cup at a time

Pour the cups in one at a time. After each cup, settle the tower from the top down. Any glass holding more than one cup keeps one and passes the extra half to each glass below. A glass always keeps everything up to one cup, so the order of settling does not change the result.

This is correct, and it is a good check on small inputs. But `poured` can be a billion. Each cup costs about `query_row²` steps, so this is far too slow at the limits.

## Pass the inflow down one row at a time

Only the total arriving at each glass matters. Say the inflow to a glass is `x`. The glass keeps `min(1, x)`, and it spills `max(0, x - 1)`, split evenly to the two glasses below. So one list of inflows per row is enough. Compute the next row's inflows from the current row, and repeat until the query row. Then cap the answer at one.

Take `poured = 4` and the query at row 2, glass 0.

| Row | Glass | Inflow | Keeps | Spills (half each way) |
|---|---|---|---|---|
| 0 | 0 | 4 | 1 | 3, so 1.5 to each glass below |
| 1 | 0 | 1.5 | 1 | 0.5, so 0.25 to each glass below |
| 1 | 1 | 1.5 | 1 | 0.5, so 0.25 to each glass below |

Glass (2, 0) gets 0.25 from (1, 0) and nothing from anywhere else. The answer is 0.25.

There are `query_row` rows, and each row has at most 100 glasses. That is O(query_row²) time and O(query_row) space. With at most 100 rows, that is a few thousand steps, however many cups are poured.
