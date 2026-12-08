## Follow every path

From each cell, step to every larger neighbour and keep the longest path found. This is correct: the longest path from a cell is one more than the longest path from its best larger neighbour. But the same cell is visited again for every path that reaches it. On a 200 by 200 grid where the values climb along many routes, the number of paths is far beyond what any computer can count, so this approach only suits small grids.

## Count smaller neighbours, then peel from the bottom

Every step goes to a larger value, so no path can return to a cell it has left. Each cell has a number of smaller neighbours, and it can only be finished once all of them are finished. Start with the cells that have no smaller neighbour. Each of these has a path of length 1. When a cell is finished, pass its length plus one to each larger neighbour, and take the largest of the lengths seen so far. Once all of a neighbour's smaller neighbours are finished, that neighbour is ready too. Each cell and each edge is handled once, so the time is O(m × n).

## A walk through example 1

Take `[[1, 2], [4, 3]]`. The smaller-neighbour counts are: 1 has none, 2 has one (the 1), 3 has one (the 2), and 4 has two (the 1 and the 3). Only the 1 starts, with length 1. It passes length 2 to its larger neighbours, the 2 and the 4. The 2 is now ready and has length 2. The 4 still waits for the 3. The 2 passes length 3 to the 3, which is ready. The 3 passes length 4 to the 4, whose last smaller neighbour is now done. The largest length is 4.

A recursive memo version works too, but a long snake-shaped path can go deeper than Python allows by default, so the peeling version is the one to write.
