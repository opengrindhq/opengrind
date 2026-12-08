## Search over (cell, removals used)

A plain breadth-first search finds the shortest route when there are no obstacles. Here, a route can pass through obstacles, but only as many as `k`. So the search must remember how many removals a route has used, not only which cell it stands on.

Treat each pair of a cell and a removal count as one state. From each state, step to a neighbour. If the neighbour is an obstacle, the count goes up by one. Skip any step that pushes the count above `k`, and visit each state once. The first time the bottom-right cell is reached, that is the shortest route.

Without a cap, the states number `m × n × k`, which is up to 2.5 million on a 40 by 40 grid.

## Cap the removals

A shortest possible route takes `m + n − 2` steps, and it passes through at most `m + n − 3` cells between the two corners. So no route ever needs more than `m + n − 3` removals. Cap the count at the smaller of `k` and `m + n − 3`. This keeps every answer the same, and the states number at most `m × n × (m + n)`, at most about 128 thousand on a 40 by 40 grid.

On the third example, `[[0, 1, 0], [1, 1, 0], [0, 0, 0]]` with `k = 1`: both neighbours of the top-left cell are obstacles, so the first step uses the removal. The search reaches `(0, 2)` at step 2 with one removal used. Then `(1, 2)` at step 3, and `(2, 2)` at step 4, with no more removals. The answer is 4.

Each state is visited once, and each visit does constant work, so the time is O(m × n × min(k, m + n)) and the space is the same.
