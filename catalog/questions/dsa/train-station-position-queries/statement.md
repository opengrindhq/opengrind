A train runs along a line of `n` stations, numbered 1 to `n` from one end to the other. It starts at station 1 at minute 0.

Its route is one loop: it runs from station 1 up to station `n`, then back down to station 1, and then repeats that loop forever. Both end stations are reached twice in each loop, once on the way out and once on the way back.

At each stop the train waits at station `i` (numbered from 1) for `dwell[i - 1]` minutes, then moves on at once. Moving between stations takes no time. Each visit is a separate stop, so station `n` and station 1 are each waited at twice per loop.

A stop that begins at minute `s` and lasts `d` minutes covers the minutes `s` through `s + d - 1`.

You are given a list of query minutes. For each query minute, return the station the train is at during that minute. Return the answers in the same order as the queries.

## Constraints

- `1 <= dwell.length <= 10^5`
- `1 <= dwell[i] <= 10^4`
- `1 <= queries.length <= 10^5`
- `0 <= queries[i] <= 10^9`
