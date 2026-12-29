A binary tree has `n` nodes, numbered 1 to `n`, with node 1 at the top. The children of node `v` are nodes `2v` and `2v + 1`. A child whose number is above `n` doesn't exist. Every node starts with the value 0.

You get a list `queries`, applied in order. A query `q` flips node `q` and every node below it. To flip a node is to turn its 0 into 1, or its 1 into 0.

The same node can be queried more than once, and the list can be empty.

Return how many nodes have the value 1 after all the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= queries.length <= 10^5`
- `1 <= queries[i] <= n`
