There are `n` cities, numbered from 0 to `n - 1`, and no roads. Then `n - 1` roads are added, one at a time. Road `i` joins the cities `edges[i][0]` and `edges[i][1]`, and can be used both ways. A road may join two cities that are already connected. It then changes no group.

Cities connected by roads, directly or through other cities, form a group. Only groups of at least two cities count. A counted group is **good** if it has an even number of cities, and **bad** if it has an odd number.

After each road, find the absolute difference between the number of good groups and the number of bad groups. Return a list of `n - 1` values, one for each road, in the order the roads are added.

The picture below shows the roads of the fourth example, with the order each one is added.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `edges` has exactly `n - 1` rows, each with two cities
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- The same pair of cities may appear more than once.
