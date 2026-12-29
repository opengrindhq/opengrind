A small town has `n` junctions, numbered 1 to `n`. Roads join pairs of junctions. Two junctions can be joined by several roads. A junction can have no roads, and no road joins a junction to itself.

`edges[i] = [u, v]` is the i-th road, and it joins junctions `u` and `v`. Either number can come first.

The load of two different junctions `a` and `b` is the number of roads that touch `a`, `b` or both. A road that joins `a` and `b` is counted once.

For each value `q` in `queries`, count the pairs of junctions `a` and `b`, with `a < b`, whose load is more than `q`. Return these counts in the same order as `queries`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 2 * 10^4`
- `1 <= edges.length <= 10^5`
- `1 <= u, v <= n` and `u != v` for every road
- `1 <= queries.length <= 20`
- `0 <= queries[j] <= edges.length`
