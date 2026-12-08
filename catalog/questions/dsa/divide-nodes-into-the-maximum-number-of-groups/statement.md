Picture an undirected graph whose vertices are labelled `1` through `n`, for a positive integer `n`. You are given `edges`, where `edges[i] = [a, b]` is a two-way link between vertices `a` and `b`. The graph may break into separate pieces that do not touch each other.

Split the nodes into `m` groups, numbered `1` to `m`, so that:

- every node is in exactly one group, and every group holds at least one node;
- for every edge `[a, b]`, the groups of `a` and `b` have numbers that differ by exactly one.

Return the largest `m` you can reach. If no split works, return `-1`.

## Constraints

- `1 <= n <= 500`
- `1 <= edges.length <= 10^4`
- `1 <= edges.length <= 10^4`
- `edges[i].length == 2`
- `1 <= edges[i][0], edges[i][1] <= n`
- `edges[i][0] != edges[i][1]`
- There is at most one edge between any pair of nodes.
