You get `n` nodes, numbered from 0 to `n - 1`, and a list of undirected `edges`. Each edge `[u, v]` joins two nodes.

The nodes are known to fit a full grid of rows and columns, with one node in every cell. Two nodes are joined by an edge exactly when their cells touch, side by side or one above the other.

Return one such grid as a list of rows, all of the same length. The picture shows the first example and one valid answer.

<figure data-figure="question"></figure>

A grid can be flipped or turned on its side, so there are several valid answers. Any of them is accepted. The grid may have just one row or one column.

## Constraints

- `2 <= n <= 5 * 10^4`
- `1 <= edges.length <= 10^5`
- `edges[i] = [u, v]` with `0 <= u < v < n`
- All edges are different.
- The edges always form such a grid.
