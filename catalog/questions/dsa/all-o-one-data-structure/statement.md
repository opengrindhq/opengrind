Write a class `AllOne` that keeps a count for each string it stores.

- `AllOne()` makes a counter with nothing stored.
- `inc(key)` adds 1 to the count of `key`. If `key` is not stored, it is stored with a count of 1.
- `dec(key)` takes 1 off the count of `key`. If the count reaches 0, `key` is removed.
- `get_max_key()` returns a key with the highest count, or `""` if nothing is stored.
- `get_min_key()` returns a key with the lowest count, or `""` if nothing is stored.

`inc` and `dec` return nothing. If several keys share the highest or the lowest count, any one of them is a correct answer.

Each call must take O(1) time on average.

A test's first call makes the `AllOne`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= key.length <= 10`
- `key` consists of lowercase English letters.
- `dec` is only called with a key that is stored.
- At most `5 * 10^4` calls in total to `inc`, `dec`, `get_max_key` and `get_min_key`.
