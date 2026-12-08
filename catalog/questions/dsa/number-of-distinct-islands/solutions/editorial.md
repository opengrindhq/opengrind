## Store each island's shape relative to its first cell

Scan the grid row by row. When a land cell turns up that has not been visited, it starts a new island. Walk the whole island with a stack, marking cells as visited. Record each cell as an offset from the starting cell, such as `(0, 1)` meaning one column to the right. Sort the offsets, and store them as one key in a set.

Why does this work? Sliding an island does not change the offsets between its cells. Two islands are the same shape exactly when their sorted offset lists match. Turning or flipping changes the offsets, so those count as different keys, as the statement asks. At the end, the size of the set is the number of distinct shapes.

Each cell is visited once, and sorting each island's offsets adds a log factor. The time is O(n * m log n) and the space is O(n * m).

## Walk through

Take example 1. The first island has cells `(0,0)`, `(0,1)`, `(1,1)`. Offsets from `(0,0)` are `(0,0)`, `(0,1)`, `(1,1)`. The second island starts at `(3,0)` with cells `(3,0)`, `(3,1)`, `(4,0)`, which give offsets `(0,0)`, `(0,1)`, `(1,0)`. The lists differ, so the set holds two keys. The answer is 2.
