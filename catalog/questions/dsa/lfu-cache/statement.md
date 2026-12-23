Write a class `LFUCache`, a cache that holds up to a fixed number of keys, each with a value.

- `LFUCache(capacity)` makes an empty cache that holds at most `capacity` keys.
- `get(key)` returns the value stored for `key`, or `-1` if `key` is not in the cache.
- `put(key, value)` stores `value` for `key`, replacing any value it had, and returns nothing.

Every key in the cache has a use count. A new key starts with a count of 1. Each later `get` or `put` on that key adds 1. A `get` on a key that is not in the cache changes nothing.

When a put brings a new key into a full cache, it first removes the key with the lowest use count. If several keys share the lowest count, it removes the one whose last use is the oldest. A removed key's count is forgotten: if the key comes back, it starts again at 1.

`get` and `put` must each take O(1) time on average.

A test's first call makes the `LFUCache`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= capacity <= 10^4`
- `0 <= key <= 10^5`
- `0 <= value <= 10^9`
- At most `2 * 10^5` calls in total to `get` and `put`.
