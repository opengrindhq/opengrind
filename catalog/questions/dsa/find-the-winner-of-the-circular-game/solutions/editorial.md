## Rotate a queue and remove

Put the friends in a queue, in order from 1 to n. Each round, the friend at the front is the first one counted. Rotate the queue so the k-th counted friend is at the front, remove that friend, and go again. The friend now at the front starts the next round, because the one who left was the last one counted.

Each round rotates at most k - 1 places, and there are n - 1 rounds, so this is O(n * k) time and O(n) space. With n at most 500, that is small enough at the limits.

## Track the winner's seat as the circle grows

Start with one friend. That friend sits at seat 0 and wins. Now picture a circle of size s, where the winner of the smaller circle of size s - 1 sits at seat f. The first leaver sits at seat k - 1 (mod s), and the next round starts right after them, so the smaller circle's seat 0 is the big circle's seat k. Seat f of the smaller circle is therefore seat (f + k) mod s of the bigger one.

On the first example, n = 7 and k = 3 (seats are counted from 0):

| Circle size | Winner's seat |
|---|---|
| 1 | 0 |
| 2 | (0 + 3) mod 2 = 1 |
| 3 | (1 + 3) mod 3 = 1 |
| 4 | (1 + 3) mod 4 = 0 |
| 5 | (0 + 3) mod 5 = 3 |
| 6 | (3 + 3) mod 6 = 0 |
| 7 | (0 + 3) mod 7 = 3 |

Seat 3 is friend 4. Each step does constant work, so this is O(n) time and O(1) space.
