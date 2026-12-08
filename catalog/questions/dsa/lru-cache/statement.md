Design a cache that holds up to a fixed number of integer keys, each with an integer value. Build the class `LRUCache` with these operations.

- `LRUCache(capacity)` creates an empty cache that holds at most `capacity` keys.
- `get(key)` returns the value stored for `key`, or `-1` if the key is not in the cache. A successful get makes the key the most recently used.
- `put(key, value)` stores a value for `key`. If the key is already present, its value is replaced. Either way, the key becomes the most recently used. If a new key doesn't fit, first remove the least recently used key.

Both `get` and `put` must run in O(1) average time per call.

## Constraints

- `1 <= capacity <= 3 * 10^3`
- `0 <= key <= 10^4`
- `0 <= value <= 10^5`
- At most `2 * 10^5` calls will be made to `get` and `put` together.
