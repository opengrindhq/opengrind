A network has `n` stations, numbered from `0` to `n - 1`. Each `edges[i] = [u, v, w]` is a two-way link between stations `u` and `v`, with weight `w`. Two stations may have more than one link between them.

A walk goes from station to station along links. It may visit a station or use a link more than once. Its cost is the bitwise AND of the weights of all the links it uses. For example, a walk over links of weights 7, 3 and 6 costs `7 & 3 & 6 = 2`.

For each `query[i] = [s, t]`, find the smallest cost of any walk from `s` to `t`, or `-1` if there is no walk. Return the answers in the order of the queries.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `0 <= edges.length <= 10^5`
- `edges[i].length == 3`
- `0 <= u, v <= n - 1` and `u != v`
- `0 <= w <= 10^5`
- `1 <= query.length <= 10^5`
- `query[i].length == 2`
- `0 <= s, t <= n - 1` and `s != t`
