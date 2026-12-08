You are given a list of words, `words`. For each pair of neighbouring words, `words[i]` and `words[i + 1]`, check whether both words have the same first letter and the same last letter.

Return a list of booleans with one entry per pair, in order. The list is one shorter than `words`, and entry `i` is true when the pair at `i` matches on both ends.

Letters are compared as they are, so upper case and lower case are different. A one-letter word has the same first letter and last letter, which is itself.

## Constraints

- `2 <= words.length <= 10^5`
- `1 <= words[i].length <= 100`
- Each word has only letters, `A` to `Z` and `a` to `z`.
