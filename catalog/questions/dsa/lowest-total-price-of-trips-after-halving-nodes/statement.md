You are given a tree with `n` nodes, numbered from 0 to `n - 1`. Each pair `[a, b]` in `edges` joins two nodes, and `price[i]` is the price of node `i`.

Each trip `[start, end]` in `trips` follows the only path in the tree between those two nodes. It pays the price of every node on that path, both ends included. If `start` and `end` are the same node, the trip pays for that node once. A trip listed twice is paid for twice.

Before the first trip, you may halve the prices of any nodes you choose, or of none. Two nodes joined by an edge can't both be halved. A halved price stays halved for every trip.

<figure data-figure="question"></figure>

Return the smallest possible total cost of all the trips together.

## Constraints

- `1 <= n <= 50`
- `edges.length == n - 1`, and `edges` forms a tree on the `n` nodes
- `price.length == n`
- `2 <= price[i] <= 1000`
- `price[i]` is even
- `1 <= trips.length <= 100`
- `0 <= trips[i][0] <= n - 1` and `0 <= trips[i][1] <= n - 1`
