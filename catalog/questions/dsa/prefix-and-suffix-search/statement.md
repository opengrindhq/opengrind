Build a word filter that finds a word by how it starts and how it ends.

Implement the `WordFilter` class:

- `WordFilter(words)` stores the list of words. A word's index is its position in the list, counted from `0`. The same word may appear more than once.
- `f(pref, suff)` returns the largest index of a word that starts with `pref` and ends with `suff`. If no word fits, it returns `-1`.

The two parts may overlap inside the word. So `aaa` starts with `aa` and also ends with `aa`. A word starts with itself and ends with itself.

A test's first call makes the `WordFilter`. Then it calls `f` one or more times. The picture below shows the words and the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 10^4`
- `1 <= words[i].length <= 7`
- `1 <= pref.length, suff.length <= 7`
- `words[i]`, `pref` and `suff` contain lowercase English letters only.
- At most `10^4` calls are made to `f`.
