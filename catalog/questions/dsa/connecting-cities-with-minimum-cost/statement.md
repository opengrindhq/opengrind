There are `n` cities, numbered from 1 to `n`, and no roads yet. `edges` lists the roads that could be built. A road `[u, v, cost]` would join cities `u` and `v` in both directions, for that cost.

Choose roads to build so that every city can be reached from every other, directly or through other cities. Return the smallest total cost, or -1 if even all the roads together can't connect every city.

The picture shows the map of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 1000`
- `1 <= edges.length <= 200000`
- Each road joins two different cities, and no two roads join the same pair.
- `1 <= cost <= 10^6`
