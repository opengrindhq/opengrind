You get a string `s` and a list of words, `word_dict`. Every word in the list is different.

Decide whether `s` can be cut into one or more pieces, read from left to right, so that every piece is one of the listed words. Every letter of `s` must be in exactly one piece. The same word may be used as many times as you need, and a word need not be used at all.

<figure data-figure="question"></figure>

Return `true` if such a cut exists, and `false` otherwise.

## Constraints

- `1 <= s.length <= 300`
- `1 <= word_dict.length <= 1000`
- `1 <= word_dict[i].length <= 20`
- `s` and every word in `word_dict` use only lowercase English letters.
- All words in `word_dict` are different.
