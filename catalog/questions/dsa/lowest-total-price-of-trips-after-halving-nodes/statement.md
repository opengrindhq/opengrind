Consider an unrooted tree with `n` nodes, numbered from 0 to `n - 1`. Each node has a price. The tree is given by `edges`, where each pair `[a, b]` joins two nodes.

A trip goes from `start` to `end` along the path between them in the tree. The cost of a trip is the sum of the prices of every node on that path, including both ends.

Before any trip, you may halve the prices of some nodes. Every price is even, so a halved price is a whole number. No two halved nodes may be neighbours in the tree.

Return the least total cost of all the trips together.

## Constraints

- `1 <= n <= 50`
- `edges.length == n - 1`, and `edges` forms a tree on the `n` nodes
- `price.length == n`
- `1 <= price[i] <= 1000`
- `price[i]` is even
- `1 <= trips.length <= 100`
- `0 <= trips[i][0] <= n - 1` and `0 <= trips[i][1] <= n - 1`
