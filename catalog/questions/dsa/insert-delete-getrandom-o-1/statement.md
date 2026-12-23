Build a set of integers that can add a value, remove a value and return a random member. Implement the class `RandomizedSet`. Its constructor takes no arguments and makes an empty set. It has three methods:

- `insert(val)` adds `val`. It returns `true` if the value was added, and `false` if it was already in the set.
- `remove(val)` takes `val` out. It returns `true` if the value was there, and `false` if it was not.
- `get_random()` returns one value from the set. Every value in the set must be equally likely.

The picture shows one test's calls, with the value each is given.

<figure data-figure="question"></figure>

Any value in the set is accepted from `get_random()`. Over a long run of picks from a small set, every value must come up.

## Constraints

- `-2^31 <= val <= 2^31 - 1`
- At most `2 * 10^5` calls are made to `insert`, `remove` and `get_random` in total.
- `get_random()` is only called when the set holds at least one value.
- Each call must take O(1) time on average.
