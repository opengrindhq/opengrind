There are `vertex_count` cities, numbered from `0` to `vertex_count - 1`. Each entry `[from, to, cost]` in `edges` is a one-way route from city `from` to city `to`. Taking the route adds `cost` to your total. A cost can be negative: that route pays you.

<figure data-figure="question"></figure>

Find the least total cost to get from city `source` to each city. Return a list with one number per city, in city order.

- City `source` costs `0`.
- A city you can't get to from `source`, by any number of routes, gets `1000000000`.
- A loop of routes that adds up to less than 0 can be taken forever, so the total has no lowest value. If there is such a loop **anywhere**, even one that `source` can't reach, return `[-1]` instead.

The routes come in any order. Two cities may have several routes between them, and a route may lead back to the city it leaves.

## Constraints

- `1 <= vertex_count <= 500`
- `0 <= edges.length <= vertex_count * vertex_count`
- `0 <= from, to < vertex_count` for every route `[from, to, cost]`
- `-1000 <= cost <= 1000`
- `0 <= source < vertex_count`
