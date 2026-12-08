Each interval `i` runs from `start[i]` to `end[i]`, and both ends belong to it.

Two intervals overlap when they share at least one point. Touching at a single point counts as overlapping.

Count the pairs of different intervals that overlap. A pair counts once, whichever interval comes first.

The answer can be larger than a 32-bit integer.

## Constraints

- `start.length == end.length`
- `1 <= start.length <= 10^5`
- `0 <= start[i] <= end[i] <= 10^9`
