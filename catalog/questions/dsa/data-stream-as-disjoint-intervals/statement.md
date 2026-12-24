Integers arrive one at a time, in any order. Report the numbers seen so far as a list of ranges.

A range `[start, end]` holds every integer from `start` to `end`, both included. Each range must be as long as possible, so two ranges never overlap or sit right next to each other. For example, `[1, 2]` and `[3, 3]` are reported as `[1, 3]`.

Build a class `SummaryRanges`:

- `SummaryRanges()` starts with no numbers.
- `add_num(value)` records that `value` has arrived. A number that has arrived before changes nothing.
- `get_intervals()` returns the ranges as `[start, end]` pairs, sorted by `start`. They hold every number seen so far and no others. If nothing has arrived, it returns an empty list.

The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= value <= 10^4`
- At most `3 * 10^4` calls are made to `add_num` and `get_intervals` in total
- At most `10^2` of those calls are to `get_intervals`
