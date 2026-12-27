You are given a connected graph with `n` vertices, numbered from 0 to `n - 1`. Each `edges[i] = [a, b, weight]` is a two-way edge between vertices `a` and `b`. No two edges join the same pair of vertices.

A spanning tree is a set of edges that connects every vertex without forming a cycle. Its total is the sum of its edge weights. A cheapest spanning tree has the smallest total possible, and there may be more than one.

- An edge is **critical** if every cheapest spanning tree uses it.
- An edge is **pseudo-critical** if some cheapest spanning trees use it, but not all.

Return two lists: first the indices of the critical edges, then the indices of the pseudo-critical edges. An edge's index is its position in `edges`, counting from 0. Each list may be in any order, and a list with no edges is empty. An edge that no cheapest spanning tree uses goes in neither list.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `1 <= edges.length <= 200`
- `edges[i].length == 3`
- `0 <= a < b < n` for each edge `[a, b, weight]`
- `1 <= weight <= 1000`
- The graph is connected.
