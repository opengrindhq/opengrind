## Try every outbound trip

A trip out is a list of right and down moves from the top-left to the bottom-right. There are C(2n - 2, n - 1) such lists, and each one can be checked in turn. For a trip out, pick its cherries and empty those cells. The best return is then the best single right-and-down path on what is left, which a simple table fills in O(n²) time. Keep the best total over every trip out.

This is correct, because once the outbound trip is fixed nothing else changes the return. It is also hopeless for 50 by 50: there are about 10²⁸ trips out. Time is O(C(2n - 2, n - 1) · n²), space O(n²).

## Step both trips together

Turn the return trip around. Walking it backwards from the bottom-right is also a right-and-down path from the top-left. So the round trip is two walkers that start together and each take right-and-down moves. A cell's cherry is picked once, however many walkers stand on it.

Both walkers always make the same number of moves, so after `t` moves they stand on cells whose row and column numbers add up to `t`. That means the pair of rows is enough to know both positions. Keep the best total for each pair of rows. Each pair comes from up to four earlier pairs. It adds the cherries of its two cells, counting one of them only if both walkers stand on it. A thorn rules the pair out.

On the first example, `[[1, 0, 1], [0, -1, 0], [1, 0, 1]]`, the walkers start together on the top-left cherry, so the best total is 1. After two moves the walkers can both be on the top-right corner (total 2, since that cherry counts once), one on the top-right and one on the bottom-left (total 3), or both on the bottom-left (total 2); the middle cell is a thorn. Both walkers end on the bottom-right cell with a best total of 4, the answer.

There are `2n - 2` steps, each with at most `n²` pairs, each checked in constant time: time O(n³), space O(n²).
