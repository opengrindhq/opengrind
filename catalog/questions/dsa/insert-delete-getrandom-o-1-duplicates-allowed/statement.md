Build a multiset of 32-bit signed integers. Unlike a set, it can hold the same value more than once. It supports three operations, each in average O(1) time:

- `insert(val)` adds one copy of `val`. It returns `true` if no copy of `val` was in the multiset before this call, and `false` if at least one was. Either way, the copy is added.
- `remove(val)` takes out one copy of `val`. It returns `true` if a copy was there and was removed, and `false` if `val` was not in the multiset. Only one copy goes, even when `val` has several.
- `get_random()` returns one value that is in the multiset. Each copy is equally likely to be picked, so a value with two copies comes back twice as often as a value with one.

Implement the class `RandomizedCollection`. Its constructor takes no arguments, and it has the three methods above.

`get_random()` is only called when the multiset holds at least one value.

Tests check that every answer from `get_random()` is a value in the multiset. Over long runs of draws from a small multiset, they also check that each value comes up in proportion to its number of copies.

## Constraints

- `-2^31 <= val <= 2^31 - 1`
- At most `2 * 10^5` calls are made to `insert`, `remove` and `get_random` in total.
- Each operation takes average O(1) time.
