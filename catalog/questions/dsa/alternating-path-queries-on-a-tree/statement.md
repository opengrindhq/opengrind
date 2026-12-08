A set of cities is joined by roads so that every city can reach every other city, and there are no loops. There are `N` cities numbered from 0 to `N - 1`. City `i` has height `heights[i]`.

`edges` lists the roads in pairs: `edges[2k]` and `edges[2k + 1]` are the two cities joined by road `k`. There are `N - 1` roads.

`queries` lists operations in groups of three, `[type, x, y]`, applied in order:
- Type 1 changes the height of city `x` to `y`.
- Type 2 asks whether the path from city `x` to city `y`, including both ends, is alternating.

A path is alternating when each step along it is strictly up or strictly down, and the direction flips at every city in between. So the heights must rise and fall in turn, with no two neighbours on the path equal. A path made of one city is alternating.

Return a list with one boolean for each type 2 query, in the order the queries appear.

## Constraints

- `2 <= N <= 10^5`, where `N` is the length of `heights`
- `0 <= heights[i] <= 10^9`
- `edges` has `2 * (N - 1)` entries and describes a tree on cities `0` to `N - 1`
- `queries` has `3 * Q` entries, with `1 <= Q <= 10^5`
- For type 1 queries, `0 <= x < N` and `0 <= y <= 10^9`
- For type 2 queries, `0 <= x < N` and `0 <= y < N`
