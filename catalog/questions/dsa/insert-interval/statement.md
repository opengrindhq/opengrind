You get a list of intervals, each written as `[start, end]`. The list is sorted by `start`, and no two intervals overlap: each one ends before the next one starts.

You also get one new interval, `new_interval`. Add it to the list, then merge any intervals that overlap it. Two intervals overlap when they share any point, and intervals that only touch at an end also overlap. For example, `[1, 3]` and `[3, 5]` merge into `[1, 5]`.

Return the resulting list. It must be sorted by `start`, and no two of its intervals may overlap. Build and return a new list.

## Constraints

- `0 <= intervals.length <= 10^4`
- `intervals[i]` has exactly two values, `start` then `end`.
- `0 <= start <= end <= 10^5` for every interval
- `intervals` is sorted by `start`, and no two intervals overlap.
- `new_interval` has exactly two values, `start` then `end`.
- `0 <= start <= end <= 10^5` for `new_interval`
