You are given `words`, a list of lowercase words that all have the same length.

Each word has a list of gaps, one for each pair of neighbouring letters. A gap is the alphabet position of a letter minus the position of the letter before it, where `a` is 0 and `z` is 25. So a word of length `m` has `m - 1` gaps, and a gap is negative when the letters step back. For example, `ace` has the gaps 2 and 2, and `cab` has the gaps -2 and 1.

Every word but one has the same list of gaps. Return that one word.

<figure data-figure="question"></figure>

## Constraints

- `3 <= words.length <= 100`
- `2 <= words[i].length <= 20`
- All words have the same length.
- Each word uses only lowercase English letters.
