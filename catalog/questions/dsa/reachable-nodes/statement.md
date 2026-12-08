A directed graph has `n` nodes, numbered from 0 to `n - 1`. Its edges are given by two lists of the same length: edge `k` goes from `sources[k]` to `targets[k]`.

For each node `i`, count the nodes that can be reached from `i` by following edges in their direction. Node `i` counts as reachable from itself.

Edges may repeat, and an edge may go from a node to itself. Neither changes which nodes are reachable.

Return a list whose entry `i` is the count for node `i`.

## Constraints

- `1 <= n <= 1000`
- `1 <= sources.length <= 1000`
- `sources.length == targets.length`
- `0 <= sources[k] <= n - 1` and `0 <= targets[k] <= n - 1`
