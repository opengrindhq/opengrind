A power network has `c` stations, numbered 1 to `c`. Each pair in `connections` is a two-way link between two stations. Stations linked directly, or through other stations, are in the same grid.

Every station starts online. Go through `queries` in order. Each query is `[t, x]`:

- `[1, x]` looks up station `x`. If `x` is online, the reply is `x`. Otherwise the reply is the smallest-numbered online station in x's grid, or `-1` if none is online.
- `[2, x]` takes station `x` offline. It never comes back.

An offline station still holds its links, so a grid never splits.

Return the replies to the lookups, in order.

<figure data-figure="question"></figure>

The same pair may be listed more than once, and a station with no links is a grid of its own. Taking a station offline again changes nothing.

## Constraints

- `1 <= c <= 100000`
- `0 <= connections.length <= 100000`, and each connection is `[a, b]` with `1 <= a, b <= c` and `a != b`
- `1 <= queries.length <= 100000`, and each query is `[t, x]` with `t` equal to 1 or 2 and `1 <= x <= c`
