A mountain array climbs strictly from its first value up to one highest value, then falls strictly down to its last value. The highest value is never the first or the last one.

You can't see the array. You're given `mountain_arr`, which offers two methods:

- `get(k)` returns the value at index `k`, counted from 0.
- `length()` returns how many values the array holds.

Given `target`, return the smallest index that holds `target`. If no index holds it, return `-1`.

<figure data-figure="question"></figure>

You may call `get` at most 100 times. More than that fails.

## Constraints

- `3 <= length <= 10^4`
- `0 <= target <= 10^9`
- `0 <= value <= 10^9` for every value in the array
