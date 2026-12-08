There is a network of `n` vertices indexed `0, 1, ..., n - 1`. The bidirectional links between vertices are supplied in a list `edges`, where each entry `edges[i] = [u, v]` joins vertex `u` with vertex `v`.

A pair of distinct vertices `(u, v)` with `u < v` is disconnected if neither vertex can reach the other along any chain of links.

Determine how many disconnected vertex pairs exist in the network.

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= 2 * 10^5`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- There are no repeated edges.
