You start with a row of `length` cells, numbered from `0`. Every cell holds `0`.

You are given a list `updates`. Each update is `[start, end, inc]`: add `inc` to every cell from `start` to `end`, both included. `inc` can be negative or `0`, and ranges can overlap.

Return the row after all the updates. If there are no updates, return the row of zeros.

<figure data-figure="question"></figure>

## Constraints

- `1 <= length <= 10^5`
- `0 <= updates.length <= 10^4`
- `updates[i].length == 3`
- `0 <= start <= end < length`
- `-1000 <= inc <= 1000`
