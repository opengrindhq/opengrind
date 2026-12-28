## Walk each suffix from the start cell

There is a count to find for every index, and the walks look tangled together. The walk from index 0 passes through the same letters as the walk from index 1. It's tempting to reuse one count to get the next.

But each walk begins on the start cell, whatever came before. So the same letter lands on a different cell in each walk. A count can go up or down from one index to the next.

So treat each index as a small question of its own. Put the robot on the start cell and carry out the moves from that index, in order. Before a move counts, check that it lands inside the grid. The first one that doesn't ends the walk.

The picture below does this for the fourth example, `RUDL`, on a grid of 3 rows and 3 columns. Watch the red cells: a walk ends the moment a move lands on one.

<figure data-figure="move-by-move"></figure>

The counts are 1, 0, 2 and 1. Index 2 gets further than index 0, because its walk begins after the `U` that stopped the first one.

### Why it's correct

The code does what the question describes, one move at a time. The only thing to get right is where it stops.

A move off the grid ends the walk, even if a later move would bring the robot back. The next picture leaves that rule out. It runs the test `up-then-back`, where the moves are `UD`.

<figure data-figure="comes-back"></figure>

`U` leaves the grid, so the count for index 0 is 0. Code that carries on counts the `D` and returns 1.

The other slip is to forget the reset. Set the row, the column and the count again for every index. On `right-stripe`, code that keeps the old position leaves the robot at the right edge, and every index after the first gets 0.

### Cost

The picture below puts all the walks of the fourth example in one grid, one row for each index. It shows how much work there can be.

<figure data-figure="every-start"></figure>

With `m` moves, the rows hold `m`, then `m - 1`, down to 1. In the worst case no walk stops early and every cell is tried. That is `m × (m + 1) / 2` moves, so the time is O(m²). For the longest string, 500 moves, it is 125,250, well inside the time limit.

The size of the grid doesn't matter, because the robot's position is just two numbers. The answer holds `m` counts, so the space is O(m).

### If the string were much longer

With 100,000 moves, about 5 billion steps would be too slow. Each count can then be looked up instead of walked.

Keep a running total of the row change over the whole string: down adds 1, up takes 1 away. From index `i`, the robot leaves by the top when this total first drops `start_pos[0] + 1` below its value just before move `i`. The other three edges work the same way, two of them with a total for the columns.

Read the string from right to left, and remember the nearest place where each total was seen. Four lookups give the first exit for each index. That is O(m) time, but at 500 moves the plain walk is simpler and fast enough.
