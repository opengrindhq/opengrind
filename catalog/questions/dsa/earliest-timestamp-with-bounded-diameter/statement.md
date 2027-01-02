You are given `n` users, numbered from 0 to `n - 1`, and a list `edges` of connections. Each connection is `[time, a, b]`: at that time, users `a` and `b` become connected, in both directions. A connection never goes away.

At any time, the network is every connection made at or before it. A network is good when both of these hold:

- Every user can reach every other user.
- The shortest path between any two users uses at most `k` connections.

Return the earliest time at which the network is good, or -1 if it never is.

<figure data-figure="question"></figure>

The connections can come in any order. Several can share a time, and the same two users can be connected more than once.

## Constraints

- `2 <= n <= 100`
- `1 <= k <= n - 1`
- `1 <= edges.length <= 2000`
- each edge is `[time, a, b]` with `0 <= time <= 10^9`, `0 <= a, b <= n - 1` and `a != b`
