## Sweep the grid once per minute

Each minute, look at every fresh orange and ask whether a rotten orange sits beside it. Rot all of those together, count the minute, and repeat until a minute changes nothing. The sweep must not rot anything as it goes, or the rot would race ahead within one minute. Collect the oranges first, then rot them.

This is correct, but slow in the worst case. The rot can take up to m·n minutes, and each minute scans every cell, so the time is O((m·n)²). At the limit of 10 by 10 that is still tiny, so it is fast enough here.

## Breadth-first search from every rotten orange at once

Put every rotten orange into a queue with minute 0. Pop a cell. Each fresh neighbour rots one minute later, so mark it rotten, give it the popped minute plus one, and queue it. Mark a cell when it is queued, so it is never queued twice. The queue stays in minute order, so the last minute popped is the answer. If any fresh orange is still left, return -1. Time O(m·n), space O(m·n).

On the first example, `grid = [[2, 1, 0, 1], [1, 0, 1, 1], [0, 1, 1, 2]]`, the two rotten corners go in at minute 0. Minute 1 rots the cells at (0,1), (1,0), (1,3) and (2,2). Minute 2 rots (0,3), (1,2) and (2,1). No fresh orange is left, so the answer is 2.
