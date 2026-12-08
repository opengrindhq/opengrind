A network has `vertex_count` cities, numbered from `0` to `vertex_count - 1`. Each entry `[from, to, cost]` in `edges` is a one-way route from city `from` to city `to`. Taking the route adds `cost` to your total. A cost can be negative, which means the route pays you.

Starting from city `source`, find the smallest total cost to reach each city. The starting city costs 0. A city that no route can reach gets the value `1000000000`.

If some loop of routes has a negative total cost, you can go round it forever and the smallest total has no lowest value. In that case return the single-item list `[-1]`. This applies to a negative loop anywhere in the network, even one that `source` can't reach.

Otherwise return one number per city, in city order.

## Constraints

- `1 <= vertex_count <= 500`
- `0 <= edges.length <= vertex_count * (vertex_count - 1)`
- `0 <= from, to < vertex_count` for every route `[from, to, cost]`
- `-1000 <= cost <= 1000`
- `0 <= source < vertex_count`
