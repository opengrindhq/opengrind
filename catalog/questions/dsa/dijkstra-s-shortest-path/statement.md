A country has `vertex_count` towns, numbered from `0` to `vertex_count - 1`. Each entry `[u, v, time]` in `edges` is a two-way road between towns `u` and `v`. Driving it in either direction takes `time` minutes.

Find the least number of minutes needed to get from the town `source` to each town. The source itself takes 0 minutes. A town that no route reaches gets `1000000000`.

Return one number per town, in town order.

<figure data-figure="question"></figure>

Two towns may be joined by more than one road, and a road may lead from a town back to itself.

## Constraints

- `1 <= vertex_count <= 10^4`
- `0 <= edges.length <= 5 * 10^4`
- `0 <= u, v < vertex_count` for every road `[u, v, time]`
- `0 <= time <= 10^4`
- `0 <= source < vertex_count`
