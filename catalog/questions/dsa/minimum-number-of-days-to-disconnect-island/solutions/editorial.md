## Try every set of cells, smallest first

The grid's state depends only on which land cells have been turned to water. So the answer is the smallest number of cells whose removal leaves the grid disconnected. Try every set of zero cells, then every set of one cell, then every set of two, and so on. For each set, turn those cells to water and count the islands. The first size that gives a count other than one is the answer.

This is exact, but the number of sets grows fast. A 30 by 30 grid with hundreds of land cells makes the search of pairs alone far too slow.

## Test zero days, then one flip, then answer two

Two facts shorten the search.

First, if the grid already has zero islands or two or more, the answer is 0.

Second, the answer is never more than 2. Once you have one island, you can always cut it with at most two turns. So after the zero-day check, only one-day cases need testing. Turn each land cell to water in turn and count the islands. If any count is not one, the answer is 1. If none works, the answer is 2.

That is O((mn)²) time: up to 900 land cells, and one island count of about 900 steps for each. The limits are small enough that this is fast. The space is O(mn) for a copy of the grid.

Walk through the 3 by 3 grid with a ring of land and a water centre. It has one island, so zero days are not enough. Turning any single ring cell to water leaves the ring as one connected path, so one day is not enough either. Turning two opposite ring cells to water splits it into two arcs, so the answer is 2.
