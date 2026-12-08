A range tracker keeps track of a set of real numbers. It is only ever asked about half-open ranges. The half-open range `[left, right)` holds every real number `x` with `left <= x < right`.

Build a class `RangeModule` with three methods:

- `add_range(left, right)` starts tracking every number in `[left, right)`. Numbers already tracked stay tracked.
- `query_range(left, right)` returns true only if every number in `[left, right)` is being tracked at that moment, and false otherwise.
- `remove_range(left, right)` stops tracking every number in `[left, right)`. Numbers outside that range stay as they were.

The constructor takes no arguments. At the start, nothing is tracked.

## Constraints

- `1 <= left < right <= 10^9` in every call
- At most `10^4` calls are made in total, across all three methods
