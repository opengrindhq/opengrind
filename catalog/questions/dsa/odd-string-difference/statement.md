You are given `words`, a list of lowercase words that all have the same length.

For a word, list the gaps between neighbouring letters: the alphabet position of each letter minus the position of the letter before it, where `a` is 0 and `z` is 25. A word of length `m` gives `m - 1` gaps. For example, `ace` has the gaps 2 and 2, since `c` is 2 after `a` and `e` is 2 after `c`.

Every word but one has the same list of gaps. Return that one word, whose list of gaps differs from the rest.

## Constraints

- `3 <= words.length <= 100`
- `2 <= words[i].length <= 20`
- All words have the same length.
- Each word uses only lowercase English letters.
