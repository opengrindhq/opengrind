## Try every order of picks

Play out every order of picks. A player to move wins if some pick either reaches the target now or leaves the other player in a losing position. This is correct, but with 20 numbers there can be 20! orders, so it is far too slow: O(n!) time, O(n) space.

## Remember the answer for each set of picks

The running total is the sum of the numbers already picked. So a position is fully described by which numbers are gone. Two different orders that pick the same numbers reach the same position, and they share one stored answer.

Each set is worked out once. There are 2^n sets, and each tries up to n picks, so the time is O(2^n * n). The stored answers take O(2^n) space.

Take the pool 1 to 3 with a target of 5, the `single-move-trap` test. Picking 3 first loses, because the second player picks 2 and reaches 5. Picking 1 first wins. After that, whichever number the second player picks, the first player has a pick that reaches 5 or more: 3 after a 2, or 2 after a 3. The set {1} is stored once, however it was reached.
