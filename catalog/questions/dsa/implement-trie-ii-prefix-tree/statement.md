Write a class `Trie` that keeps a collection of words and counts them. The same word can be stored more than once, and each stored copy counts on its own.

- `Trie()` makes an empty collection.
- `insert(word)` adds one copy of `word` and returns nothing.
- `count_words_equal_to(word)` returns how many stored copies are exactly `word`.
- `count_words_starting_with(prefix)` returns how many stored copies begin with `prefix`. A word begins with itself, so a copy equal to `prefix` counts too.
- `erase(word)` removes one stored copy of `word` and returns nothing. It is only called when at least one copy is stored.

Both counts are 0 when nothing matches. A test's first call makes the `Trie`. Then it calls the methods in order and checks what each call returns. The picture below shows the calls of the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length, prefix.length <= 2000`
- `word` and `prefix` hold only lowercase English letters.
- At most `3 * 10^4` calls in total to `insert`, `count_words_equal_to`, `count_words_starting_with` and `erase`.
