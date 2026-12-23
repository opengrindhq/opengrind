A garden is a straight strip from point 0 to point `n`. It has `n + 1` taps, one at each whole point 0, 1, ..., `n`.

When tap `i` is open, it waters every spot from `i - ranges[i]` to `i + ranges[i]`, both ends included. Any part of that stretch outside the garden is ignored.

Return the fewest taps you must open to water the whole garden. Every spot counts, also the ground between two whole points. If even all the taps together leave a dry spot, return -1.

The picture shows the fourth example, with one bar for each tap.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
- `ranges.length == n + 1`
- `0 <= ranges[i] <= 100`
