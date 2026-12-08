A graph has `n` nodes, numbered from 0 to `n - 1`. `scores[i]` is the score of node `i`. Each `edges[i] = [a, b]` is an undirected edge that joins nodes `a` and `b`.

A node sequence `[v0, v1, v2, v3]` of length four is valid when all four nodes are different, and each two nodes next to each other in it are joined by an edge: `v0` to `v1`, `v1` to `v2`, and `v2` to `v3`.

The score of a sequence is the sum of the scores of its four nodes. Return the highest score of any valid sequence, or `-1` if no valid sequence exists.

## Constraints

- `4 <= scores.length <= 5 * 10^4`
- `1 <= scores[i] <= 10^8`
- `0 <= edges.length <= 5 * 10^4`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] <= scores.length - 1`
- `edges[i][0] != edges[i][1]`
- No two edges join the same pair of nodes.
