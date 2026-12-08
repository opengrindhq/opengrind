Start with the numbers `1` to `m` in a list, in increasing order. Then handle the queries one at a time. For each query `v`:

- Find where `v` sits in the current list. Positions count from 0. Record that position.
- Move `v` to the front of the list. The other numbers keep their order.

Return the recorded positions, in the order the queries were handled.

## Constraints

- `1 <= m <= 10^3`
- `1 <= queries.length <= m`
- `1 <= queries[i] <= m`
