There are `n` nodes numbered from 0 to `n - 1`, joined by two-way roads. Node `i` has value `values[i]`. Each road `[u, v, time]` joins nodes `u` and `v` and takes `time` seconds to cross, in either direction.

A round trip starts at node 0 and ends at node 0. It may cross any road more than once and pass through any node more than once. Its time is the total seconds of every road it crosses, and that time must be at most `max_time`. A trip that never leaves node 0 is allowed, and it takes no time.

The quality of a round trip is the sum of the values of the distinct nodes it visits. A node counts once, however many times the trip passes it. Node 0 always counts, because every trip visits it.

Return the highest quality of any round trip.

## Constraints

- `1 <= n <= 1000`
- `0 <= values[i] <= 10^8`
- `0 <= edges.length <= 2000`
- Each road is `[u, v, time]` with `0 <= u < v <= n - 1`
- `10 <= time <= 100`
- `10 <= max_time <= 100`
- Every pair `[u, v]` appears at most once.
- At most four roads meet at any node.
- The graph may not be connected.
