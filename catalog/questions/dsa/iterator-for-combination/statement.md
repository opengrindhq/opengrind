Build a class that goes through every way to pick a fixed number of letters from a string, in dictionary order.

The class is `CombinationIterator`.

- `CombinationIterator(characters, combination_length)` takes the letters to pick from and how many letters each combination must have.
- `next()` returns the next combination as a string, starting with the first one. Its letters keep the order they have in `characters`.
- `has_next()` returns `true` if at least one combination has not been returned yet, and `false` otherwise.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= combination_length <= characters.length <= 15`
- `characters` holds distinct lowercase English letters in ascending order.
- At most `10^4` calls are made to `next()` and `has_next()` together.
- `next()` is only called when a combination is still left.
