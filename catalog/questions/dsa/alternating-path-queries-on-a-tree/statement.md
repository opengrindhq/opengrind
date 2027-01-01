`N` cities, numbered 0 to `N - 1`, are joined by `N - 1` roads. Every city can reach every other city, and there are no loops, so exactly one path joins any two cities. City `i` has height `heights[i]`.

`edges` lists the roads in pairs: road `k` joins cities `edges[2k]` and `edges[2k + 1]`.

`queries` lists operations in groups of three, `[type, x, y]`. Apply them in order:

- Type 1 changes the height of city `x` to `y`. The change stays for all later operations.
- Type 2 asks whether the path from city `x` to city `y`, both ends included, is alternating.

A path is alternating when every step goes strictly up or strictly down, and each step goes the opposite way to the one before it. So two neighbours on the path never have equal heights. A path of one city is alternating.

<figure data-figure="question"></figure>

Return a list with one boolean for each type 2 query, in order. If there are none, return an empty list.

## Constraints

- `2 <= N <= 10^5`, where `N` is the length of `heights`
- `0 <= heights[i] <= 10^9`
- `edges` has `2 * (N - 1)` entries and describes a tree on cities `0` to `N - 1`
- `queries` has `3 * Q` entries, with `1 <= Q <= 10^5`
- For type 1 queries, `0 <= x < N` and `0 <= y <= 10^9`
- For type 2 queries, `0 <= x < N` and `0 <= y < N`
