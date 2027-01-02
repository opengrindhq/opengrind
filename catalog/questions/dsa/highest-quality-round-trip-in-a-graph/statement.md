There are `n` nodes, numbered from 0 to `n - 1`, and two-way roads between them. Node `i` has the value `values[i]`. Each road `[u, v, time]` joins nodes `u` and `v`, and crossing it in either direction takes `time` seconds.

A round trip starts at node 0 and ends at node 0. It may cross a road more than once and visit a node more than once. Every crossing adds its seconds to the trip's time, and the total must be at most `max_time`. A trip that stays at node 0 and takes no time is allowed.

The quality of a round trip is the sum of the values of the different nodes it visits. Each node counts once, however many times the trip visits it. Node 0 always counts.

Return the highest quality of any round trip.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `0 <= values[i] <= 10^8`
- `0 <= edges.length <= 2000`
- Each road is `[u, v, time]` with `0 <= u < v <= n - 1`.
- `10 <= time <= 100`
- `10 <= max_time <= 100`
- At most one road joins any pair of nodes.
- At most four roads meet at any node.
- Some nodes may have no route to node 0.
