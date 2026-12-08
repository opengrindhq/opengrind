Build a word filter that finds a word by how it starts and how it ends at the same time.

Implement the `WordFilter` class:

- `WordFilter(words)` stores the list of words. A word's index is its position in the list, counted from `0`.
- `f(pref, suff)` returns the largest index of a word that starts with `pref` and ends with `suff`. If no word fits, it returns `-1`.

The two parts may overlap inside the word. So `aaa` starts with `aa` and also ends with `aa`.

## Constraints

- `1 <= words.length <= 10^4`
- `1 <= words[i].length <= 7`
- `1 <= pref.length, suff.length <= 7`
- `words[i]`, `pref` and `suff` contain lowercase English letters only.
- At most `10^4` calls are made to `f`.
