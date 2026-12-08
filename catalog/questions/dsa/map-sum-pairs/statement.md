Build a table that maps text keys to numbers, and can total the values of every key that starts with a given prefix.

Implement the `MapSum` class:

- `MapSum()` creates an empty table.
- `insert(key, val)` stores `val` under `key`. If `key` is already in the table, the new value replaces the old one.
- `sum(prefix)` returns the total of the values stored under every key that begins with `prefix`. It returns 0 if no key begins with it.

A key counts as starting with a prefix when the prefix is its first letters. A key that is exactly the prefix counts too.

## Constraints

- `1 <= key.length, prefix.length <= 50`
- `key` and `prefix` use lowercase English letters only.
- `1 <= val <= 1000`
- At most 50 calls are made to `insert` and `sum` in total.
