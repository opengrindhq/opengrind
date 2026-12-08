A tree has `n` nodes numbered from 0 to `n - 1`, joined by `n - 1` edges. Node `i` has a price `price[i]`.

Pick any node as the root. From the root, a path runs out to any node, and the root alone also counts as a path. The price sum of a path is the total price of the nodes on it. For a chosen root, the spread is the largest price sum over its paths minus the smallest price sum over its paths.

Return the largest spread over all choices of root.

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- `0 <= edges[i][0], edges[i][1] <= n - 1`, and the edges form a tree.
- `price.length == n`
- `1 <= price[i] <= 10^5`
