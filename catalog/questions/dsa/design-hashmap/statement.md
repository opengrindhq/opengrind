Write a class `MyHashMap` that keeps pairs of a key and a value. Do not use the language's built-in hash table, dictionary or map types.

- `MyHashMap()` creates an empty map.
- `put(key, value)` stores the pair. If the key is already stored, its value is replaced.
- `get(key)` returns the value stored under the key, or `-1` if the key is not stored.
- `remove(key)` deletes the key and its value. If the key is not stored, nothing happens.

The picture below shows the calls of the first example, in order, with what each is given.

<figure data-figure="question"></figure>

## Constraints

- `0 <= key <= 10^6`
- `0 <= value <= 10^6`
- Keys and values are integers. `0` is a real key and a real value.
- At most `10^4` calls are made in total to `put`, `get` and `remove`.
