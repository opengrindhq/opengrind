Write a class `Trie` that stores a collection of words. The same word can be stored more than once, and each stored copy counts on its own.

The class has these methods:

- `Trie()` creates an empty collection.
- `insert(word)` adds one copy of `word`.
- `count_words_equal_to(word)` returns how many stored copies equal `word`.
- `count_words_starting_with(prefix)` returns how many stored copies begin with `prefix`. A copy that equals `prefix` also counts.
- `erase(word)` removes one stored copy of `word`.

## Constraints

- `1 <= word.length, prefix.length <= 2000`.
- `word` and `prefix` consist only of lowercase English letters.
- At most `3 * 10^4` calls in total will be made to `insert`, `count_words_equal_to`, `count_words_starting_with` and `erase`.
- Each call to `erase` names a word that has at least one stored copy at that moment.
