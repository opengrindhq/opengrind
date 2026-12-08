You start with a row of `length` cells, all holding `0`. You are given a list of updates. Each update is `[start, end, inc]`: add `inc` to every cell from index `start` to index `end`, with both ends included.

Apply the updates in the order they are given, and return the row after all of them.

## Constraints

- `1 <= length <= 10^5`
- `0 <= updates.length <= 10^4`
- `updates[i].length == 3`
- `0 <= start <= end < length`
- `-1000 <= inc <= 1000`
