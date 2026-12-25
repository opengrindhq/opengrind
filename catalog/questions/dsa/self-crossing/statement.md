You start at the point `(0, 0)` of a flat map and walk a path of straight legs. The array `distance` gives the length of each leg, in order.

The first leg goes north for `distance[0]` metres. The next goes west for `distance[1]`, the next south for `distance[2]`, and the next east for `distance[3]`. Then the directions repeat in the same order: north, west, south, east.

Return `true` if the path ever crosses or touches a point it has already been to. The starting point counts. Otherwise return `false`.

The picture below shows the first three legs of the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= distance.length <= 10^5`
- `1 <= distance[i] <= 10^5`
