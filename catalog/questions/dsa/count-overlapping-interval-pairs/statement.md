Interval `i` runs from `start[i]` to `end[i]`, and both ends belong to it. The intervals come in any order, and some may be the same.

<figure data-figure="question"></figure>

Two intervals overlap when they share at least one point. Touching at a single point counts.

Return the number of pairs of intervals that overlap. Count each pair once. An interval is never paired with itself.

The answer may not fit in a 32-bit integer.

## Constraints

- `1 <= start.length = end.length <= 10^5`
- `0 <= start[i] <= end[i] <= 10^9`
