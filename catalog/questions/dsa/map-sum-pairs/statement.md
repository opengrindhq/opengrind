Write a class `MapSum` that stores a number under each text key, and can add up the numbers of all keys that start the same way.

- `MapSum()` makes an empty object.
- `insert(key, val)` stores `val` under `key` and returns nothing. If `key` is already stored, the new value replaces the old one.
- `sum(prefix)` returns the total of the values of every stored key that starts with `prefix`, or 0 if there is none. A key starts with itself.

A test's first call makes the `MapSum`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= key.length, prefix.length <= 50`
- `key` and `prefix` hold only lowercase English letters.
- `1 <= val <= 1000`
- At most 50 calls in total to `insert` and `sum`.
