Design a store that keeps several values for the same key, each stored under its own timestamp. For a key and a timestamp, it returns the value that was stored at the latest time not after that timestamp.

Implement the `TimeMap` class:

- `TimeMap()` creates an empty store.
- `set(key, value, timestamp)` stores `value` under `key` at `timestamp`.
- `get(key, timestamp)` returns the value stored under `key` at the largest stored timestamp that is less than or equal to `timestamp`. If no such value exists, it returns an empty string.

## Constraints

- `1 <= key.length <= 100` and `1 <= value.length <= 100`
- Keys and values are made of lowercase English letters and digits.
- `1 <= timestamp <= 10^7`
- Timestamps given to `set` are strictly increasing over the life of the object.
- At most `2 * 10^5` calls are made to `set` and `get` in total.
