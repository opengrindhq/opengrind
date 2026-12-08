Design a counter for strings. It keeps a count for each string it has seen, and it supports these operations:

- `inc(key)` adds one to the count of `key`. A key that is not yet stored starts at a count of 1.
- `dec(key)` takes one off the count of `key`. The key is always stored before this call. When its count reaches 0, remove the key.
- `get_max_key()` returns one key that has the highest count. If nothing is stored, return `""`.
- `get_min_key()` returns one key that has the lowest count. If nothing is stored, return `""`.

If several keys share the highest or the lowest count, any one of them is a correct answer.

Each operation must run in O(1) average time.

## Constraints

- `1 <= key.length <= 10`
- `key` consists of lowercase English letters.
- Every call to `dec` is for a key that is stored.
- At most `5 * 10^4` calls in total are made to `inc`, `dec`, `get_max_key` and `get_min_key`.
