Build a cache with a fixed capacity that holds a value for each key. It supports two operations:

- `get(key)` returns the value stored under `key`, or `-1` if the key is not in the cache.
- `put(key, value)` stores a value under `key`. If the key is already in the cache, its value is replaced. If the key is new and the cache is full, first remove one key to make room.

Every key has a use count. The count goes up by one each time the key is read by `get` or written by `put`. A key added for the first time starts with a count of 1. A `get` on a key that is not in the cache changes nothing.

When a key has to be removed, remove the one with the lowest use count. If several keys share the lowest count, remove the one that was used least recently among them.

Both operations must run in O(1) average time.

## Constraints

- `1 <= capacity <= 10^4`
- `0 <= key <= 10^5`
- `0 <= value <= 10^9`
- At most `2 * 10^5` calls are made to `get` and `put` in total.
