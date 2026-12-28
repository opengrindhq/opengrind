An undirected weighted graph has `n` nodes, labelled from 0 to `n - 1`. Edge `i` is given as `edges[i] = [a, b, w]`: it joins nodes `a` and `b` and has weight `w`.

An edge with weight -1 is unknown. Every other edge has a positive weight, and you can't change it.

Give every unknown edge an integer weight from 1 to `2 * 10^9`, so that the shortest distance from `source` to `destination` is exactly `target`. The length of a route is the sum of its edges' weights, and the shortest distance is the length of the shortest route.

<figure data-figure="question"></figure>

Return every edge as `[a, b, w]`, known ones included, with the unknown weights filled in. The edges may be in any order, and any weights that work are accepted. If no weights work, return an empty list.

## Constraints

- `2 <= n <= 100`
- `1 <= edges.length <= n * (n - 1) / 2`
- `edges[i].length == 3`
- `0 <= a, b < n` and `a != b` for each edge `[a, b, w]`
- `w` is -1, or an integer from 1 to `10^7`
- `0 <= source, destination < n` and `source != destination`
- `1 <= target <= 10^9`
- The graph is connected, and no two edges join the same pair of nodes.
- There may be no unknown edge at all.
