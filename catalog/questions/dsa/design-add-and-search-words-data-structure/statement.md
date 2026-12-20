Build a dictionary that stores words and answers searches in which a dot stands for any letter.

Implement the class `WordDictionary`:

- `WordDictionary()` creates an empty dictionary.
- `add_word(word)` stores `word`. The same word may be added more than once.
- `search(word)` returns `true` if some stored word matches `word`, and `false` otherwise, including when nothing has been added.

A query matches a stored word when both have the same length and agree at every position. A dot `.` in the query agrees with any one letter. Any other character must be the same letter.

<figure data-figure="question"></figure>

## Constraints

- Every word given to `add_word` has between `1` and `25` lowercase letters.
- Every query given to `search` has between `1` and `25` characters, each a lowercase letter or a dot.
- A query has at most `3` dots.
- In total, `add_word` and `search` are called at most `10^4` times.
