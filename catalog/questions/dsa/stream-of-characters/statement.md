Letters arrive one at a time. After each one you must say whether the letters received so far end with one of a fixed list of words.

Implement the class `StreamChecker`:

- `StreamChecker(words)` sets up the checker with a list of words.
- `query(letter)` records one more lowercase letter from the stream. It returns `true` when some non-empty ending of all the letters received so far is one of the words, and `false` otherwise.

For example, if the word `tea` is in the list, then after the letters `t`, `e` and `a` arrive, the query for `a` returns `true`, because the stream ends with `tea`. Later letters can still produce matches, so the check is made again after every letter.

## Constraints

- `1 <= words.length <= 2000`
- `1 <= words[i].length <= 200`
- `words[i]` and `letter` use only lowercase English letters.
- At most `4 * 10^4` calls to `query` are made.
