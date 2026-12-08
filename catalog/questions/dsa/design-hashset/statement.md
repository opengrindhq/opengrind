Build a set of whole numbers that supports three operations, without using any built-in hash table, set or map type.

- `add(key)` puts `key` into the set. If `key` is already there, nothing changes.
- `remove(key)` takes `key` out of the set. If `key` is not there, nothing changes.
- `contains(key)` returns whether `key` is in the set right now.

The set starts empty.

## Constraints

- `0 <= key <= 10^6`
- At most `10^4` calls are made to `add`, `remove` and `contains` in total.
