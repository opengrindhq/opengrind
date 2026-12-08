Each entry of the 2D array `pairs` is a one-way link. Entry `i` is `[start_i, end_i]`, a link that leads from `start_i` to `end_i`.

A line of links is valid when each link after the first begins at the number where the link before it stopped: `end_(i-1) == start_i`, for every position `i` after the first.

Return any valid line that uses every link exactly once. The inputs are generated so that at least one valid line exists.

## Constraints

- `1 <= pairs.length <= 10^5`
- `pairs[i].length == 2`
- `0 <= start_i, end_i <= 10^9`
- `start_i != end_i`
- No two pairs are exactly the same.
- At least one valid line of the pairs exists.
