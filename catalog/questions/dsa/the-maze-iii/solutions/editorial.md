## Shortest route with the smallest letters

This is the shortest-distance search over resting places, with two changes. Each queued state keeps the letters of its route as well as its distance. And a roll that passes over the hole ends at the hole, because the ball drops in there.

Order the queue by distance first, then by letters. Each roll adds at least one cell, so a longer route always has a larger distance. So when two routes reach the same resting place, the one with the smaller distance wins, and on a tie the smaller letters win. Keep the best state per resting place, and only replace it with a better one. The first time the hole comes out of the queue, its letters are the answer: no shorter or smaller route can still be waiting.

If the queue runs out first, the answer is `impossible`.

On the second example, `ball = [1, 1]` and `hole = [3, 1]`:

| Taken | Distance | Letters | Roll | Covers | New state |
|---|---|---|---|---|---|
| (1, 1) | 0 | "" | right | 2 cells, to (1, 3) | 2, "r" |
| (1, 3) | 2 | "r" | down | 2 cells, to (3, 3) | 4, "rd" |
| (3, 3) | 4 | "rd" | left | 2 cells, to the hole at (3, 1) | 6, "rdl" |

The hole comes out of the queue with distance 6 and letters "rdl", so the answer is `rdl`.

There are at most `m n` resting places, each with four rolls of at most `m + n` cells. Each state stores a string of up to `m n` letters, so the time is O(m n (m + n) + m n log(m n)) with string comparisons, and the space is O(m n (m + n)).
