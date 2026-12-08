Design an iterator for a string that is stored in compressed form. The compressed string is a sequence of letters, and each letter is followed by a count: how many times that letter appears in the original string. A count is a whole number with one or more digits, so `a12` means twelve copies of `a`, and `a2b1` means `aab`.

Implement the class `StringIterator`:

- `StringIterator(compressedString)` stores the compressed string.
- `next()` returns the next letter of the original string and moves past it. When no letters remain, it returns a single space, `' '`.
- `hasNext()` returns true if at least one letter of the original string has not been returned yet, and false otherwise.

Counts can be very large, so the iterator must not build the original string.

## Constraints

- `1 <= compressedString.length <= 1000`
- `compressedString` holds only lower-case and upper-case English letters and digits.
- Each letter is followed by exactly one count, and every count is at least `1` and at most `10^9`.
- Letters are case-sensitive: `a` and `A` are different letters.
- At most 100 calls are made to `next` and `hasNext` in total.
