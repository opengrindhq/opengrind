Build a set of whole numbers. Do not use any built-in hash table, set or map type.

Implement the class `MyHashSet`. Its constructor takes no arguments and makes an empty set. It has three methods:

- `add(key)` puts `key` into the set. If `key` is already there, nothing changes.
- `remove(key)` takes `key` out of the set. If `key` is not there, nothing changes.
- `contains(key)` returns `true` if `key` is in the set now, and `false` if it is not.

The picture shows one test's calls, with the key each is given.

<figure data-figure="question"></figure>

## Constraints

- `0 <= key <= 10^6`
- At most `10^4` calls are made to `add`, `remove` and `contains` in total.
