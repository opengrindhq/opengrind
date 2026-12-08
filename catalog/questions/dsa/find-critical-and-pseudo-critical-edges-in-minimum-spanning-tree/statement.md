Consider a network of `n` vertices, labelled from 0 to `n - 1`, and joined by weighted links. The network is connected. Each link is `edges[i] = [a, b, weight]`, a two-way connection between `a` and `b` that costs `weight`. In every edge the first vertex is smaller than the second, and no pair of vertices appears twice.

A spanning tree of the graph is a set of edges that reaches every vertex without forming a cycle. Its total weight is the sum of its edge weights. A cheapest spanning tree is one with the smallest possible total. The graph may have more than one cheapest spanning tree.

An edge is critical when it appears in every cheapest spanning tree. Leaving it out makes the cheapest total go up, or makes the graph unable to connect. An edge is pseudo-critical when some cheapest spanning trees use it and others do not.

Return two lists. The first holds the indices of the critical edges. The second holds the indices of the pseudo-critical edges. An edge's index is its position in `edges`, counting from 0. Each list may be in any order. An edge that is neither critical nor pseudo-critical appears in neither list.

## Constraints

- `2 <= n <= 100`
- `1 <= edges.length <= 200`
- `edges[i].length == 3`
- `0 <= a < b < n` for each edge `[a, b, weight]`
- `1 <= weight <= 1000`
