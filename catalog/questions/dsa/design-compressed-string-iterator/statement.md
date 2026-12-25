Write a class `StringIterator` that returns the letters of a compressed string one at a time.

In a compressed string, each letter is followed by its count: how many times it appears in a row in the original string. A count is a whole number with one or more digits. So `a2b1` stands for `aab`, and `a12` stands for twelve copies of `a`.

- `StringIterator(compressed_string)` makes the iterator for the compressed string.
- `next()` returns the next letter of the original string and moves past it. When no letter is left, it returns a single space, `' '`.
- `has_next()` returns true if at least one letter is left to return, and false otherwise. It uses up no letter.

Counts can be very large, so the iterator must not build the original string.

The same letter may appear with a count more than once, even side by side: `a2a1` stands for `aaa`.

A test's first call makes the `StringIterator`. Then it calls its methods in order and checks what each call returns. It may call `next` when nothing is left. The picture below shows the compressed string of the first example, and the calls that follow.

<figure data-figure="question"></figure>

## Constraints

- `2 <= compressed_string.length <= 1000`
- `compressed_string` holds only lower-case and upper-case English letters and digits. It starts with a letter.
- Each letter is followed by exactly one count, and every count is at least `1` and at most `10^9`.
- Letters are case-sensitive: `a` and `A` are different letters.
- At most 100 calls are made to `next` and `has_next` in total.
