## Try every number of stones and test whether it is a square

Decide each pile size from 0 up to n. A pile is winning when some square move leaves the other player a losing pile. So for each size i, try every number k from 1 to i, test whether k is a perfect square, and if it is, check whether the pile i - k is losing. Record the answer for i, and move to i + 1.

The pile of size 0 is losing, because the player to move has no move. Every later size is decided from the sizes below it, so one pass is enough.

This version tries every number of stones up to the pile, whether or not it is a square, and it does not stop after a winning move. It is correct, but the work is O(n^2): about five billion checks at n = 100000. That is far too slow.

## Stop at the first square that reaches a losing pile

The same table is built in the same order, but the scan for each size stops at the first square that leaves a losing pile. A winning size needs only one such move, so the scan usually stops early. A losing size has no such move, so its scan runs through every square it can use.

Take n = 7. Work up from 0. Size 0 is losing. Size 1 takes 1 to reach 0, which is losing, so 1 is winning. Size 2 can only take 1, to reach 1, which is winning, so 2 is losing. Size 3 takes 1 to reach 2, a losing pile, so 3 is winning. Size 4 takes 4 to reach 0, so it is winning. Size 5 can reach 4 or 1, both winning, so it is losing. Size 6 takes 1 to reach 5, a losing pile, so it is winning. Size 7 can reach 6 or 3, both winning, so 7 is losing: the first player loses.

The worst case is still O(n sqrt(n)), when the scan runs through every square for each losing size. The table itself takes O(n) space.
