There are `n` servers, numbered from 0 to `n - 1`, joined by cables into a tree: there are `n - 1` cables, and one route links every pair of servers. Cable `i` joins servers `edges[i][0]` and `edges[i][1]`, and it has a length of `edges[i][2]`. The distance between two servers is the total length of the cables on the route between them.

A server `c` can link two other servers `a` and `b`, with `a < b`, when all of these hold:

- neither `a` nor `b` is `c`;
- the distance from `c` to `a` is a multiple of `signal_speed`;
- the distance from `c` to `b` is a multiple of `signal_speed`;
- the route from `c` to `a` and the route from `c` to `b` share no cable.

For every server `c`, count the pairs of servers that `c` can link. Return a list `count` with one entry per server: `count[i]` is how many pairs server `i` can link, so the list has `n` entries.

## Constraints

- `2 <= n <= 1000`
- `edges.length == n - 1`
- `edges[i].length == 3`
- `0 <= edges[i][0], edges[i][1] < n`
- `1 <= edges[i][2] <= 10^6`
- `1 <= signal_speed <= 10^6`
- `edges` describes a tree
