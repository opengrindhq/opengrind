There are `n` cities, numbered from 0 to `n - 1`. At the start there are no roads. Then `n - 1` roads are added one at a time. Road `i` joins the cities `edges[i][0]` and `edges[i][1]`. If those two cities are already connected, nothing changes.

After each road, look at the groups of connected cities. Only groups with at least two cities count. A counted group is good if its number of cities is even, and bad if it is odd. A city alone does not count.

After each road, find the absolute difference between the number of good groups and the number of bad groups. Return a list of `n - 1` values, one for each road, in the order the roads are added.

## Constraints

- `2 <= n <= 10^5`
- `edges` has exactly `n - 1` rows, each with two cities
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- The same pair of cities may appear more than once.
