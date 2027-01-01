A complete graph has `n` vertices, numbered 1 to `n`, and one edge between every two of them. You may delete any set of its edges.

After the deletions, the vertices fall into connected components. Two vertices are in the same component when a path of remaining edges joins them. A vertex with no edges left is a component by itself.

<figure data-figure="question"></figure>

Count the sets of edges whose deletion leaves exactly `k` connected components. Return the count modulo `m`.

Deleting nothing is not allowed. This matters only when `k` is 1, because the untouched graph is one component.

## Constraints

- `2 <= n <= 100`
- `1 <= k <= n`
- `2 <= m <= 1000000007`
