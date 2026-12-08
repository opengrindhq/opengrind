Picture `n` points numbered from `0` to `n - 1`, with links between some pairs of them. Each entry `edges[i] = [u, v]` is one link that runs both ways between points `u` and `v`. Two points share at most one link, and no point is linked to itself.

A loop is a closed route. It begins at one point, travels along links without reusing any link, and comes back to that same point. The size of a loop is the number of links it travels.

Find the size of the smallest loop. When the points contain no loop at all, the answer is `-1`.

## Constraints

- `2 <= n <= 1000`
- `1 <= edges.length <= 1000`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n` and `edges[i][0] != edges[i][1]`
- No edge appears twice, in either order.
