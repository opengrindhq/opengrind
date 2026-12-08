## Walk for each query

For each query, start at the top-left cell and walk through every cell below that value, counting the cells the walk reaches. A cell that is not below the query ends the walk there, so it is never counted. This is correct, but the walks repeat each other. With 10,000 queries and 100,000 cells, the work can reach about 10^9 steps: O(k · m · n) time, O(m · n) space.

## Grow the walk in query order

Two facts make this fast. A larger query lets the walk use every cell a smaller query could use, so the walk only grows as the query rises. And if the queries are handled from smallest to largest, the walk never has to start over.

Keep a min-heap of the walk's edge cells, keyed by value, and mark a cell as seen when it is pushed. For each query in order, pop the cheapest edge cell while its value is below the query. Count each one and push its unseen neighbours. Stop when the cheapest edge cell is at or above the query. The running count is that query's answer. Put each answer back in the position of its query.

Each cell is pushed and popped once, so the time is O(m · n · log(m · n)) plus O(k · log k) to sort the queries. The space is O(m · n).

Walkthrough on the first example, `grid = [[2,3,1],[4,9,5],[6,2,8]]` with queries `[3, 5, 10]`. The queries are handled in the order 3, 5, 10.

| Query | Cells popped, in order (value) | Total collected | Answer |
|---|---|---|---|
| 3 | (0,0) = 2 | 1 | 1 |
| 5 | (0,1) = 3, (0,2) = 1, (1,0) = 4 | 4 | 4 |
| 10 | (1,2) = 5, (2,0) = 6, (2,1) = 2, (2,2) = 8, (1,1) = 9 | 9 | 9 |

For query 5, the cell (1,2) holds 5, which is not below 5, so it waits in the heap for the next query.
