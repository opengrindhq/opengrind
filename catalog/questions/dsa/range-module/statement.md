A range tracker remembers which real numbers it has been told to track. It always works with half-open ranges. The half-open range `[left, right)` holds every real number `x` with `left <= x < right`.

Build a class `RangeModule` with three methods:

- `add_range(left, right)` starts tracking every number in `[left, right)`. Numbers already tracked stay tracked.
- `query_range(left, right)` returns true only if every number in `[left, right)` is being tracked at that moment, and false otherwise.
- `remove_range(left, right)` stops tracking every number in `[left, right)`. Numbers in it that weren't tracked stay untracked, and numbers outside it stay as they were.

The constructor takes no arguments. At the start, nothing is tracked.

The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `left` and `right` are integers, and `1 <= left < right <= 10^9` in every call
- At most `10^4` calls are made in total, across all three methods
