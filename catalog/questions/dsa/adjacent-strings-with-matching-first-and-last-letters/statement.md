You are given a list of words, `words`. For each pair of neighbouring words, `words[i]` and `words[i + 1]`, compare their first letters and their last letters.

Return a list of booleans with one entry per pair, in order. Entry `i` is true when `words[i]` and `words[i + 1]` have the same first letter and the same last letter. The returned list is one shorter than `words`.

Upper case and lower case are different letters, so `A` and `a` are not the same. In a one-letter word, that letter is both the first and the last.

<figure data-figure="question"></figure>

## Constraints

- `2 <= words.length <= 10^5`
- `1 <= words[i].length <= 100`
- Each word has only letters, `A` to `Z` and `a` to `z`.
