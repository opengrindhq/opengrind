You have a list that starts as the numbers `1` to `m`, in increasing order. You also get `queries`, a list of numbers from `1` to `m`. A number can be queried more than once.

Handle the queries in order. For each query `v`:

1. Find the position of `v` in the list as it is now, counting from 0.
2. Move `v` to the front of the list. The other numbers keep their order.

Return the positions you found, one for each query, in the same order as the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m <= 10^3`
- `1 <= queries.length <= 10^3`
- `1 <= queries[i] <= m`
