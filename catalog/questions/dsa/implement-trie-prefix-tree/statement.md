Write a class `Trie` that keeps a collection of words and answers two questions about it.

- `Trie()` makes an empty collection.
- `insert(word)` adds `word` and returns nothing. A word may be added more than once; adding it again changes nothing.
- `search(word)` returns true if `word` itself was added, and false otherwise. The start of an added word doesn't count unless it was added on its own.
- `starts_with(prefix)` returns true if at least one added word begins with `prefix`, and false otherwise. A word begins with itself.

A test's first call makes the `Trie`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length, prefix.length <= 2000`
- `word` and `prefix` hold only lowercase English letters.
- At most `3 * 10^4` calls in total to `insert`, `search` and `starts_with`.
