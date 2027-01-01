There are `n` servers, numbered from 0 to `n - 1`. They are joined by `n - 1` cables into a tree, so exactly one route joins any two servers. Cable `i` joins servers `edges[i][0]` and `edges[i][1]`, and its length is `edges[i][2]`. The distance between two servers is the total length of the cables on the route between them.

Server `c` can link two other servers, `a` and `b`, when both of these hold:

- the distance from `c` to `a` and the distance from `c` to `b` are both multiples of `signal_speed`;
- the route from `c` to `a` and the route from `c` to `b` share no cable.

The pair `a`, `b` is the same as the pair `b`, `a`, and counts once. Neither server of a pair can be `c` itself.

<figure data-figure="question"></figure>

Return a list with `n` entries, where entry `c` is the number of pairs that server `c` can link.

## Constraints

- `2 <= n <= 1000`
- `edges.length == n - 1`
- `edges[i].length == 3`
- `0 <= edges[i][0], edges[i][1] < n`
- `1 <= edges[i][2] <= 10^6`
- `1 <= signal_speed <= 10^6`
- `edges` describes a tree
