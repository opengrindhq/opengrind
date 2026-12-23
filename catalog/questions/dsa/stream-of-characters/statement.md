Letters arrive one at a time. After each one, say whether the letters so far end with a word from a fixed list.

Implement the class `StreamChecker`:

- `StreamChecker(words)` takes the list of words. The same word may appear more than once.
- `query(letter)` adds one letter to the stream. It returns `true` when the letters received so far end with at least one of the words, and `false` otherwise.

The word must end at the newest letter, but it may start anywhere before it. Letters stay in the stream after a match, so they can be part of a later match too.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 2000`
- `1 <= words[i].length <= 200`
- `words[i]` and `letter` use only lowercase English letters.
- At most `4 * 10^4` calls to `query` are made.
