A directed graph has `n` nodes, numbered from 0 to `n - 1`. Two lists of the same length give its edges: edge `k` goes from node `sources[k]` to node `targets[k]`, and can be followed only in that direction.

For each node, count the nodes you can reach from it by following edges. A node always reaches itself, so every count is at least 1.

<figure data-figure="question"></figure>

The same edge may be listed more than once, and an edge may go from a node to itself. Neither changes which nodes can be reached. Some nodes may have no edges at all.

Return a list of `n` counts, where entry `i` is the count for node `i`.

## Constraints

- `1 <= n <= 1000`
- `1 <= sources.length <= 1000`
- `sources.length == targets.length`
- `0 <= sources[k] <= n - 1` and `0 <= targets[k] <= n - 1`
