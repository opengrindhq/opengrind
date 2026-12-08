## Try every jump from every place reached

Keep a list of places to visit, starting with the first position, and a set of places already seen. Take a place off the list and try each jump length from it, adding each new place you reach. As soon as the last position is reached, the answer is yes. If the list runs out first, the answer is no.

It is correct, because every reachable place gets visited. But a place is checked once for each jump length it allows, so in the worst case the work is O(n²) time, with O(n) space for the seen set. At 10,000 positions that is up to about 50 million steps, and the count grows with the square of the length.

## Keep the furthest place reachable so far

Walk forward once. Keep `reach`, the farthest index you can get to so far, starting at 0. At each index `i`, first check that `i` is not past `reach`. If it is, you can't get to it, so stop. Otherwise, standing on `i` lets you reach up to `i + nums[i]`, so raise `reach` to that. As soon as `reach` covers the last index, the answer is yes.

Take `[1, 4, 0, 2]`. At index 0, `reach` is 1. At index 1, which is within reach, `reach` becomes 5, which covers the last index 3, so the answer is yes. The walk looked at two places and stopped.

Take `[2, 0, 0, 5]`. At index 0, `reach` is 2. At indexes 1 and 2 the values are 0, so `reach` stays at 2. At index 3, which is past `reach`, the walk stops with no. The answer is no.

Each index is visited once, so the time is O(n), and only a few numbers are kept, so the space is O(1).
