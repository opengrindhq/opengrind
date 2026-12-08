An undirected weighted graph has `n` nodes, labelled from 0 to n - 1. Edge `i` is given as `edges[i] = [a, b, w]`. It joins nodes `a` and `b` and has weight `w`.

Some edges have weight -1, which means their weight is not known yet. Every other edge has a positive weight, and that weight must stay as it is.

Give every unknown edge a positive integer weight, at most `2 * 10^9`, so that the shortest distance from `source` to `destination` is exactly `target`. The shortest distance is the smallest total weight of any walk from `source` to `destination`.

If that is possible, return every edge, including the known ones, with the unknown weights filled in. The edges may be in any order, and any set of weights that works is accepted. If it is not possible, return an empty list.

## Constraints

- `1 <= n <= 100`
- `1 <= edges.length <= n * (n - 1) / 2`
- `edges[i].length == 3`
- `0 <= a, b < n` and `a != b` for each edge `[a, b, w]`
- `w` is -1, or an integer from 1 to 10^7
- `0 <= source, destination < n` and `source != destination`
- `1 <= target <= 10^9`
- The graph is connected, and no two edges join the same pair of nodes.
