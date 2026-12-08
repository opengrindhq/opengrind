There is a binary tree of nodes labelled 1 to `n`, with node 1 at the top. The children of node `v` are nodes `2v` and `2v + 1`, provided those labels are at most `n`. Every node starts at 0.

You get a list of queries, applied in order. A query on node `q` inverts node `q` and every node beneath it. Inverting a node changes 0 to 1 and 1 to 0.

After all queries are applied, return how many nodes are 1.

## Constraints

- `1 <= n <= 10^5`
- `0 <= queries.length <= 10^5`
- `1 <= queries[i] <= n`
