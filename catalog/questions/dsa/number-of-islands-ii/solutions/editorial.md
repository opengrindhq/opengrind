## Merge islands as cells arrive

Recounting the whole map after every operation works, but each count scans up to a million cells, and there can be ten thousand operations. Instead, track the islands as they change.

When a cell turns to land, it starts as its own island, so the count goes up by one. Then look at its four neighbours. Each land neighbour belongs to some island. If that island is different from the new cell's island, the two merge, and the count goes down by one. If the neighbour is already in the same island, nothing changes. A parent pointer for each land cell, with union-find lookups, tells us which island a cell is in.

A cell that is already land is skipped, so the count stays the same.

The time is near-linear in the number of operations, and the space is O(n * m) for the parent array.

## Walk through

Take example 1, a 3 by 3 map with operations `[0,0]`, `[0,1]`, `[2,2]`, `[1,1]`, `[1,0]`. Cell `[0,0]` makes one island. Cell `[0,1]` makes a second island, merges with the first, and the count is 1. Cell `[2,2]` makes a new island: 2. Cell `[1,1]` makes a new island, touches `[0,1]` above, and merges: 2. Cell `[1,0]` makes a new island and merges with the island above it and to its right, which is already one island: still 2. The answer is `[1, 1, 2, 2, 2]`.
