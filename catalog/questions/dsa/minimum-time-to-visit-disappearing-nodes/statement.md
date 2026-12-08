There are `n` junctions, numbered `0` to `n - 1`, and some of them are joined by two-way roads. Each road is given as `[u, v, length]`: crossing it in either direction takes `length` time units. Two junctions may be joined by several roads, and some junctions may have no road at all, so the graph can be disconnected.

Junction `i` vanishes from the map at time `disappear[i]`. You can only arrive at it if you get there strictly before that time. You start at junction 0 at time 0. Waiting never helps, so you only need to think about the fastest way through the roads.

Return an array `answer` where `answer[i]` is the least time at which you can reach junction `i` from junction 0 while it is still on the map. If junction `i` cannot be reached in time, `answer[i]` is `-1`.

## Constraints

- `1 <= n <= 5 * 10^4`
- `0 <= edges.length <= 10^5`
- `edges[i] == [u, v, length]`
- `0 <= u, v <= n - 1`
- `1 <= length <= 10^5`
- `disappear.length == n`
- `1 <= disappear[i] <= 10^5`
