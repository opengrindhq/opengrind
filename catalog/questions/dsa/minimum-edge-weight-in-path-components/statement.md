There are `n` stops, numbered 0 to `n - 1`, joined by one-way roads. Each road is given as `[source, destination, weight]`, where `weight` is its toll. The roads come in any order.

At most one road leaves each stop, and at most one road arrives at it. The roads never form a loop. So the roads form separate **routes**: each route begins at a stop where no road arrives, and follows the roads until it reaches a stop where no road leaves.

For each route, report `[begin, finish, cheapest]`: the stop where it begins, the stop where it finishes, and the lowest toll among its roads. Return the reports sorted by `begin`, smallest first.

A route has at least one road, so a stop with no roads gets no report. If there are no roads, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= n - 1`
- `edges[i]` is `[source, destination, weight]`, with `0 <= source, destination < n` and `source != destination`
- `0 <= weight <= 10^9`
- Each stop has at most one outgoing and at most one incoming road, and the roads form no loops.
