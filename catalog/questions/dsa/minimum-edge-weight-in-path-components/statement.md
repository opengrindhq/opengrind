Picture `n` labelled stops, numbered 0 to `n - 1`, linked by one-way roads. Each road runs from one stop to another and carries a toll.

Every stop has at most one road leaving it and at most one road arriving at it. A route never loops back to a stop it has already passed, and no road leads from a stop to itself. Stops with no roads at all belong to no route.

Each route is a run of stops with a clear beginning and ending. The beginning is a stop that no road arrives at, and the ending is the stop where the run runs out of roads. Every route uses at least one road.

For each route, report `[begin, finish, cheapest]`: where it starts, where it finishes, and the lowest toll among its roads. Sort the reports by `begin`, smallest first. The number of routes is the length of your list. With no roads at all, return an empty list.

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= n - 1`
- `edges[i]` is `[source, destination, weight]`, with `0 <= source, destination < n` and `source != destination`
- `0 <= weight <= 10^9`
- Each stop has at most one outgoing and at most one incoming road, and the roads form no loops.
