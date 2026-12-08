A network has `n` stations, numbered from `0` to `n - 1`. Each link joins two stations and carries a weight. You get `edges`, where `edges[i] = [u, v, w]` means a two-way link joins stations `u` and `v`, with weight `w`.

A walk is a sequence of stations in which each neighbouring pair is joined by a link. A walk may visit the same station or use the same link more than once. The cost of a walk is the bitwise AND of the weights of every link it uses, counting each use. For example, a walk over links of weights 7, 3 and 6 costs `7 & 3 & 6 = 2`.

You also get `query`, where `query[i] = [s, t]`. For each pair, find the smallest cost of any walk that starts at station `s` and ends at station `t`. If no walk joins them, the answer is `-1`.

Return the answers in the same order as the queries.

## Constraints

- `2 <= n <= 10^5`
- `0 <= edges.length <= 10^5`
- `edges[i].length == 3`
- `0 <= u, v <= n - 1` and `u != v`
- `0 <= w <= 10^5`
- `1 <= query.length <= 10^5`
- `query[i].length == 2`
- `0 <= s, t <= n - 1` and `s != t`
