You are given a list of distinct words, `words`, in lowercase letters.

A prefix of a word is its first few letters: at least one, and up to the whole word. For each word, find its shortest prefix that no other word in the list starts with.

<figure data-figure="question"></figure>

Return one prefix per word, in the same order as `words`.

## Constraints
- `1 <= words.length <= 10^4`
- Every word has at least one letter, and the total length of all words is less than `10^4`.
- The words contain only lowercase letters `a` to `z`.
- No word is a prefix of another word, so every word has such a prefix.
