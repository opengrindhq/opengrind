Build a counter that records website hits and answers how many of them happened recently.

Each hit comes with a timestamp in whole seconds. The counter supports two operations:

- `hit(timestamp)` records one hit at that second. Several hits can share a second.
- `get_hits(timestamp)` returns how many recorded hits fall in the 300 seconds ending at that second. A hit at second `t` counts for a query at second `q` when `q - 300 < t <= q`.

Timestamps never decrease from one call to the next.

## Constraints

- `1 <= timestamp <= 2 * 10^9`
- Timestamps never decrease from one call to the next.
- At most 300 calls in total to `hit` and `get_hits`.
