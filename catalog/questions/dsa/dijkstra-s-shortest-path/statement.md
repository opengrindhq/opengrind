A country has `vertex_count` towns, numbered from `0` to `vertex_count - 1`. Each entry `[u, v, time]` in `edges` is a two-way road between towns `u` and `v`. Travelling the road in either direction takes `time` minutes.

Starting from the town `source`, find the least number of minutes needed to reach each town. The starting town takes 0 minutes. A town that no road can reach gets the value `1000000000`.

Return one number per town, in town order.

## Constraints

- `1 <= vertex_count <= 10^4`
- `0 <= edges.length <= vertex_count * (vertex_count - 1) / 2`
- `0 <= u, v < vertex_count` for every road `[u, v, time]`
- `0 <= time <= 10^4`
- `0 <= source < vertex_count`
