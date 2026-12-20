Write a class `LRUCache`, a cache that holds up to a fixed number of keys, each with a value.

- `LRUCache(capacity)` makes an empty cache that holds at most `capacity` keys.
- `get(key)` returns the value stored for `key`, or `-1` if `key` is not in the cache.
- `put(key, value)` stores `value` for `key`, replacing any value it had, and returns nothing.

A get that finds its key, and every put, counts as a use of that key. When a put brings a new key into a full cache, it first removes the least recently used key: the one whose last use is the oldest. A put on a key already stored removes nothing.

`get` and `put` must each take O(1) time on average.

A test's first call makes the `LRUCache`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= capacity <= 3 * 10^3`
- `0 <= key <= 10^4`
- `0 <= value <= 10^5`
- At most `2 * 10^5` calls in total to `get` and `put`.
