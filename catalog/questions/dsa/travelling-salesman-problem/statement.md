There are `N` cities, numbered `0` to `N - 1`. `dist[i][j]` is the cost of going straight from city `i` to city `j`. Going back from `j` to `i` may cost a different amount.

A tour starts at city `0`, visits every other city exactly once, and returns to city `0`. Its cost is the sum of its legs, including the leg home.

<figure data-figure="question"></figure>

Return the cost of the cheapest tour. The answer can be too large for a 32-bit integer.

## Constraints

- `N == dist.length == dist[i].length`
- `2 <= N <= 16`
- `0 <= dist[i][j] <= 10^9`
- `dist[i][i]` is `0`, and no tour uses it.
