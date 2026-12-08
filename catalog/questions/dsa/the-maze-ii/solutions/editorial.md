## Shortest path over the resting places

The ball only ever stops at the end of a roll, so the search works on resting places. Treat each resting place as a node, and each roll from it as an edge. The cost of an edge is the number of cells the roll covers, because that is the distance the question counts.

Start at the start cell with distance zero, and keep a table of the best distance found so far for each resting place. Keep a priority queue of unfinished places, always taking the cheapest next. From each place taken, roll in the four directions. If a roll gives a shorter distance to the place where it ends, record it and queue that place. The first time the destination is taken from the queue, its distance is final, so return it. If the queue runs out first, the answer is -1.

Rolling over the destination does not stop the ball there, so only a roll that ends on it counts.

On the second example, `start = [1, 1]` and `destination = [3, 1]`:

| Taken | Distance | Roll | Covers | New distance |
|---|---|---|---|---|
| (1, 1) | 0 | right | 2 cells, to (1, 3) | 2 |
| (1, 3) | 2 | down | 2 cells, to (3, 3) | 4 |
| (3, 3) | 4 | left | 2 cells, to (3, 1) | 6 |

The destination is taken with distance 6, so the answer is 6.

There are at most `m n` resting places, each with four rolls of at most `m + n` cells. Rolling costs O(m n (m + n)) in total, and the priority queue adds O(m n log(m n)). The table takes O(m n) space.
