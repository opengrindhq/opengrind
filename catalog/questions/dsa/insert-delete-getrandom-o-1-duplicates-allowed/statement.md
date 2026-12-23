Write a class `RandomizedCollection`, a collection of integers that can hold the same value more than once. Each time a value is held is one copy of it.

- `RandomizedCollection()` makes an empty collection.
- `insert(val)` adds one copy of `val`. It returns `true` if the collection held no copy of `val` before the call, and `false` if it did. The copy is added either way.
- `remove(val)` takes out one copy of `val` and returns `true`. If there is no copy, it changes nothing and returns `false`.
- `get_random()` returns the value of one copy, picked at random. Every copy is equally likely, so a value with two copies is twice as likely as a value with one.

Each method must take O(1) time on average.

A test's first call makes the `RandomizedCollection`. Then it calls its methods in order and checks what each call returns. `get_random` may return any value the collection holds. Over long runs of draws, a test also checks that values come up in proportion to their copies.

The picture below shows the calls of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `-2^31 <= val <= 2^31 - 1`
- At most `2 * 10^5` calls in total to `insert`, `remove` and `get_random`.
- The collection holds at least one copy whenever `get_random` is called.
