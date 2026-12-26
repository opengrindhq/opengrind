You are given a directed graph with `n` nodes, numbered from `0` to `n - 1`, and a list of directed edges. Edge `edges[i] = [u, v]` goes from node `u` to node `v`. You are also given a start node `start` and a target node `target`.

You may reverse any edge. To reverse the edge from `x` to `y`, remove it and add an edge from `y` to `x` in its place. Each reversal counts as one operation. Edges you don't reverse stay as they are.

The first example is drawn below.

<figure data-figure="question"></figure>

Return the minimum number of reversals needed so that at least one directed path runs from `start` to `target`. If no number of reversals can make that happen, return `-1`.

## Constraints

- `2 <= n <= 3000`
- `1 <= edges.length <= 3000`
- `0 <= edges[i][0], edges[i][1] <= n - 1`
- `edges[i][0] != edges[i][1]`
- `0 <= start, target <= n - 1`
- The same edge may appear more than once; each copy is a separate edge. `start` and `target` may be the same node, and then the answer is `0`.
