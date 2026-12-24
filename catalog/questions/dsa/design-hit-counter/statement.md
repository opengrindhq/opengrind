Build a counter that records hits on a website and says how many came recently. Every call carries the second it happens.

Implement the class `HitCounter`:

- `HitCounter()` starts with no hits.
- `hit(timestamp)` records one hit at second `timestamp`. Several hits can share a second, and each one counts.
- `getHits(timestamp)` returns how many hits came in the 300 seconds ending at second `timestamp`. A hit at second `t` counts when `timestamp - 300 < t <= timestamp`, so a hit exactly 300 seconds old does not.

Timestamps never decrease from one call to the next, across both methods. If no hit counts, return `0`.

The picture shows the fourth example: its hits, and the 300 seconds its last query asks about.

<figure data-figure="question"></figure>

## Constraints

- `1 <= timestamp <= 2 * 10^9`
- There are at most 300 calls to `hit` and `getHits` in total.
