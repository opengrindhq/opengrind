You can't see a mountain array directly. It has at least three values. It climbs strictly from its first value up to one highest value, then falls strictly down to its last value. The highest value is never the first or the last one.

You're given `mountain_arr`, which offers two methods:

- `get(k)` returns the value at index `k`.
- `length()` returns how many values the array holds.

Given `target`, return the smallest index `k` where `get(k)` equals `target`. If no index holds `target`, return `-1`.

## Constraints

- `3 <= length <= 10^4`
- `0 <= target <= 10^9`
- `0 <= value <= 10^9` for every value in the array
- Your solution makes at most 100 calls to `get`. More than that fails.
