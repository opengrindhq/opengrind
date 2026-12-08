## Try every way to move cables

One move at a time, the network can be searched for a plan: pick a cable, move it, check whether the network is connected, and keep the best plan. The search space grows far too fast to finish on a network of any real size.

## Merge pieces, then count

Think about the computers as pieces: groups that can already reach each other. Start with every computer in its own piece. Read the cables one by one. A cable that joins two different pieces merges them, and the piece count drops by one. A cable that joins two computers in the same piece does nothing to the count, and it is spare: it can be moved without splitting anything.

Joining `c` pieces into one takes `c - 1` moves, and each move takes one spare cable. So the answer is `c - 1`, as long as there are enough cables. A connected network needs at least `n - 1` cables in all. If there are fewer, the answer is `-1`.

The pieces are tracked with a disjoint set, where each computer points toward a representative of its piece. Looking up a piece follows those pointers, and path halving keeps them short.

Walk through `n = 5`, `connections = [[0, 1], [1, 2], [2, 0], [3, 4]]`. There are four cables, which is `n - 1`, so the answer is not `-1`:

| Cable | Pieces before | Joins two pieces? | Pieces after |
|---|---|---|---|
| 0-1 | 5 | yes | 4 |
| 1-2 | 4 | yes | 3 |
| 2-0 | 3 | no, already one piece | 3 |
| 3-4 | 3 | yes | 2 |

Two pieces remain, so the answer is `2 - 1 = 1`. The spare cable 2-0 is the one to move, to join computer 2 with computer 3.

Reading the cables takes O((n + m) log n) time at worst with path halving alone, and close to linear in practice. Joining the smaller piece into the larger one makes it nearly linear. The structure needs O(n) space.
