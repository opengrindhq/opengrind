Build a set of 32-bit signed integers. It supports three operations, each in average O(1) time:

- `insert(val)` adds `val` to the set. It returns `true` if the value was added, and `false` if it was already in the set.
- `remove(val)` takes `val` out of the set. It returns `true` if the value was there, and `false` if it was not.
- `get_random()` returns one value that is in the set. Every value in the set must be equally likely to come back. Tests check that each answer is in the set and, over long runs of draws, that no value is left out.

Implement the class `RandomizedSet`. Its constructor takes no arguments, and it has the three methods above.

`get_random()` is only called when the set holds at least one value.

## Constraints

- `-2^31 <= val <= 2^31 - 1`
- At most `2 * 10^5` calls are made to `insert`, `remove` and `get_random` in total.
- Each operation takes average O(1) time.
