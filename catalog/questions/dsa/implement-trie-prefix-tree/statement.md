Write a class `Trie` that remembers a collection of words and answers two kinds of question about it. Words are added one at a time, and any word can be added more than once.

The class has these methods:

- `Trie()` creates an empty collection.
- `insert(word)` adds `word` to the collection.
- `search(word)` returns true if `word` was added before, and false otherwise. A prefix of a stored word is not stored unless it was added on its own.
- `starts_with(prefix)` returns true if at least one stored word begins with `prefix`, and false otherwise.

## Constraints

- `1 <= word.length, prefix.length <= 2000`.
- `word` and `prefix` consist only of lowercase English letters.
- At most `3 * 10^4` calls in total will be made to `insert`, `search` and `starts_with`.
