Build a class that walks through every way of picking a fixed number of letters from a string, in dictionary order.

The class is `CombinationIterator`.

- `CombinationIterator(characters, combination_length)` takes a string of distinct lowercase letters, already in ascending order, and the number of letters each combination must have.
- `next()` returns the next combination as a string. The letters keep the order they have in `characters`, and the combinations come out in dictionary order.
- `has_next()` returns `true` if at least one combination is still left, and `false` otherwise.

`next()` is only called when a combination is still left.

## Constraints

- `1 <= combination_length <= characters.length <= 15`
- `characters` holds distinct lowercase English letters in ascending order.
- At most `10^4` calls are made to `next()` and `has_next()` together.
