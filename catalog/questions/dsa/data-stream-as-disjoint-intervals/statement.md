Non-negative integers arrive one at a time. The numbers seen so far can always be written as a list of disjoint ranges. Each range `[start, end]` covers every whole number from `start` to `end`. Ranges never overlap, and no two ranges sit right next to each other: `[1, 2]` and `[3, 3]` are written as `[1, 3]`.

Implement the class `SummaryRanges`:

- `SummaryRanges()` starts with an empty stream.
- `add_num(value)` records one more integer, `value`. A number that has been seen before changes nothing.
- `get_intervals()` returns the ranges covering the numbers seen so far, as `[start, end]` pairs sorted by `start`.

## Constraints

- `0 <= value <= 10^4`
- At most `3 * 10^4` calls are made to `add_num` and `get_intervals` in total.
- At most `10^2` calls are made to `get_intervals`.
