You are given `n` users numbered from 0 to `n - 1`, and a list `edges` of connections. Each connection is `[time, a, b]`: at that timestamp users `a` and `b` become connected. Connections can come in any order, and several can share a timestamp.

After a timestamp, the network is every connection made at or before it. A network is good when every pair of users can reach each other, and the shortest path between any two users uses at most `k` connections.

Return the earliest timestamp at which the network is good, or -1 if it never is. The answer is always one of the connection times.

## Constraints

- `2 <= n <= 100`
- `1 <= k <= n - 1`
- `1 <= edges.length <= 2000`
- each edge is `[time, a, b]` with `0 <= time <= 10^9`, `0 <= a, b <= n - 1` and `a != b`
