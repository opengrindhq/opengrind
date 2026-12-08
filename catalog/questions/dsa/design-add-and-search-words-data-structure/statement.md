Build a dictionary that remembers words and answers queries about them.

Implement the class `WordDictionary`:

- `WordDictionary()` creates an empty dictionary.
- `add_word(word)` stores `word` so that it can be matched later. The same word may be added more than once.
- `search(word)` returns `true` if some stored word matches `word`, and `false` otherwise. A letter in the query must equal the stored letter in the same place, except that a dot `.` in the query matches any single letter.

A query only matches a stored word of exactly the same length.

## Constraints

- Every word given to `add_word` has between `1` and `25` lowercase letters.
- Every query given to `search` has between `1` and `25` characters, each a lowercase letter or a dot.
- A query has at most `2` dots.
- In total, `add_word` and `search` are called at most `10^4` times.
