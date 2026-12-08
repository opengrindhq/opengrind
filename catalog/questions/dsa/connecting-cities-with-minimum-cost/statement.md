There are `n` cities, labelled from 1 to `n`. Each road in `edges` joins two cities. A road is written as `[u, v, cost]`: it joins city `u` and city `v` in both directions, and building it costs `cost`. No two roads join the same pair of cities.

Find the minimum total cost of building roads so that every city can reach every other city. Return that cost. If no set of roads can connect all the cities, return -1.

## Constraints

- `1 <= n <= 1000`
- `1 <= edges.length <= 200000`
- Each road joins two different cities.
- `1 <= cost <= 10^6`
