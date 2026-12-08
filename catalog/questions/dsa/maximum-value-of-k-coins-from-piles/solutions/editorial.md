## Try every count from every stack

Taking coins from one stack always means taking its top coins, so each stack only offers a count: take 0, 1, 2 and so on. Try every combination of counts across the stacks, keeping the best total that uses exactly k coins. This is correct, but the number of combinations grows very fast with the number of stacks. It is exponential in the number of stacks, so it is too slow on the largest inputs.

## Combine the stacks one at a time

Keep a table `best`, where `best[j]` is the most value you can hold after taking at most `j` coins from the stacks seen so far. Start with zeros: before any stack, taking nothing is worth nothing.

To add a stack, first make prefix sums of its coins, so that `prefix[t]` is the value of its top `t` coins. Then build a new table. For each count `j`, try every `t` from 0 up to the number of coins in this stack (and up to `j`): take `t` coins from this stack and fill the other `j - t` coins from the old table. Keep the largest result.

Taking at most `j` coins gives the same answer as taking exactly `j`, because every coin is worth at least 1, so a larger count is never worse.

On the stacks `[2, 2, 5]`, `[9, 1]` and `[4]` with `k = 4`: after the first stack the table is `[0, 2, 4, 9, 9]`. After the second it is `[0, 9, 11, 13, 18]`. The third stack cannot beat 18 at four coins, so the answer is 18.

Only the top `k` coins of a stack ever matter, so each stack costs at most `k` times its own size. The total time is O(S × k), where S is the number of coins, and the space is O(k).
